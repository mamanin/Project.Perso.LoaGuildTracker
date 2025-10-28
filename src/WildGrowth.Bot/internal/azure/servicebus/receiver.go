package servicebus

import (
	"context"
	"fmt"
	"time"
	"wildgrowth/bot/internal/observability"

	"github.com/Azure/azure-sdk-for-go/sdk/messaging/azservicebus"
)

// ReceivedMessage is an alias for azservicebus.ReceivedMessage.
type ReceivedMessage = azservicebus.ReceivedMessage

// Receiver represents a service bus queue receiver.
type Receiver struct {
	receiver *azservicebus.Receiver
	logger   observability.Logger

	stopChan chan struct{}
	doneChan chan struct{}
}

// MessageState represents the state of a message.
type MessageState int

const (
	_         MessageState = iota
	Completed              // Completed is the state when a message has been successfully processed.
	Abandoned              // Abandoned is the state when a message processing has failed and should be retried.
)

// NewReceiver creates a new service bus receiver for the specified queue.
func NewReceiver(client *Client, queueName string) (*Receiver, error) {
	receiver, err := client.client.NewReceiverForQueue(queueName, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create queue receiver: %w", err)
	}

	return &Receiver{
		receiver: receiver,
		logger:   client.logger,
		stopChan: make(chan struct{}, 1),
		doneChan: make(chan struct{}, 1),
	}, nil
}

// Start starts the receiver routine.
func (r *Receiver) Start(mChan chan *azservicebus.ReceivedMessage) {
	go r.receiverRoutine(mChan)
}

// Close stops the receiver routine.
func (r *Receiver) Close(ctx context.Context) error {
	close(r.stopChan)

	select {
	case <-r.doneChan:
		return nil
	case <-ctx.Done():
		return fmt.Errorf("timeout waiting for receiver to stop")
	}
}

// receiverRoutine is the routine for receiving messages.
func (r *Receiver) receiverRoutine(mChan chan *azservicebus.ReceivedMessage) {
	defer close(r.doneChan)

	for {
		select {
		case <-r.stopChan:
			return
		default:
			toCtx, cancel := context.WithTimeout(context.Background(), 3*time.Second)

			m, err := r.receiver.ReceiveMessages(toCtx, 100, nil)
			cancel()

			if err != nil { // No messages, wait and retry
				time.Sleep(time.Second * 1)
				continue
			}

			for _, msg := range m {
				mChan <- msg
			}
		}
	}
}

// UnlockMessage terminates the specified message based on its state.
func (r *Receiver) UnlockMessage(s MessageState, msg *azservicebus.ReceivedMessage) {
	toCtx, aCancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer aCancel()

	switch s {
	case Completed:
		r.completeMessage(toCtx, msg)
	case Abandoned:
		r.abandonMessage(toCtx, msg)
	}
}

// completeMessage completes the specified message.
func (r *Receiver) completeMessage(ctx context.Context, msg *azservicebus.ReceivedMessage) {
	if aErr := r.receiver.CompleteMessage(ctx, msg, nil); aErr != nil {
		r.logger.Error(aErr, "Failed to complete message: %v", aErr)
	}
}

// abandonMessage abandons the specified message.
func (r *Receiver) abandonMessage(ctx context.Context, msg *azservicebus.ReceivedMessage) {
	if aErr := r.receiver.AbandonMessage(ctx, msg, nil); aErr != nil {
		r.logger.Error(aErr, "Failed to abandon message: %v", aErr)
	}
}
