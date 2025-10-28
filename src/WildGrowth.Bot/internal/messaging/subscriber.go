package messaging

import (
	"context"
	"encoding/json"
	"fmt"
	"wildgrowth/bot/internal/azure/servicebus"
	"wildgrowth/bot/internal/observability"
)

// EventHandler is an interface for handling messages from the event notify queue.
type EventHandler interface {
	Handle(*MessageEnvelope) error
}

// notificationEventHandler is a function type that implements the EventHandler interface.
type notificationEventHandler func(msg *MessageEnvelope) error

// Handle executes the handler function.
func (h notificationEventHandler) Handle(msg *MessageEnvelope) error {
	return h(msg)
}

// Subscriber is responsible for receiving messages from the event notify queue.
type Subscriber struct {
	receiver *servicebus.Receiver
	logger   observability.Logger

	msgChan    chan *servicebus.ReceivedMessage
	msgHandler EventHandler

	stopChan chan struct{}
	doneChan chan struct{}
}

// NewSubscriber creates a new Subscriber for sending messages to the specified queue.
func NewSubscriber(client *servicebus.Client, log observability.Logger, queueName string) (*Subscriber, error) {
	r, err := servicebus.NewReceiver(client, queueName)
	if err != nil {
		return nil, fmt.Errorf("failed to create receiver: %w", err)
	}

	return &Subscriber{
		receiver: r,
		logger:   log,

		msgChan:    make(chan *servicebus.ReceivedMessage, 100),
		msgHandler: nil,

		stopChan: make(chan struct{}, 1),
		doneChan: make(chan struct{}, 1),
	}, nil
}

// AddHandler adds a message handler to the Subscriber.
func (s *Subscriber) AddHandler(handler func(msg *MessageEnvelope) error) {
	s.msgHandler = notificationEventHandler(handler)
}

// Start starts the Subscriber.
func (s *Subscriber) Start() error {
	if s.receiver == nil {
		return fmt.Errorf("receiver is not initialized")
	}

	if s.msgHandler == nil {
		return fmt.Errorf("message handler is not set")
	}

	go s.handleRoutine()
	s.receiver.Start(s.msgChan)
	return nil
}

// Close closes the Subscriber.
func (s *Subscriber) Close(ctx context.Context) error {
	if s.receiver == nil {
		return nil
	}

	if err := s.receiver.Close(ctx); err != nil {
		return fmt.Errorf("failed to close receiver: %w", err)
	}

	close(s.stopChan)

	select {
	case <-s.doneChan:
		return nil
	case <-ctx.Done():
		return fmt.Errorf("timeout waiting for subscriber to stop")
	}
}

// handleRoutine handles an incoming message.
func (s *Subscriber) handleRoutine() {
	defer close(s.doneChan)

	for {
		select {
		case <-s.stopChan:
			return
		case msg := <-s.msgChan:
			s.handleMessage(msg)
		}
	}
}

// handleMessage processes a single message.
func (s *Subscriber) handleMessage(msg *servicebus.ReceivedMessage) {
	var envelope MessageEnvelope

	if err := json.Unmarshal(msg.Body, &envelope); err != nil {
		s.logger.Error(err, "Failed to unmarshal received message: %v", err)

		s.receiver.UnlockMessage(servicebus.Abandoned, msg)
		return
	}

	if err := s.msgHandler.Handle(&envelope); err != nil {
		s.logger.Error(err, "Failed to handle message: %v", err)

		s.receiver.UnlockMessage(servicebus.Abandoned, msg)
		return
	}

	s.receiver.UnlockMessage(servicebus.Completed, msg)
}
