package probes

import (
	"context"
	"errors"
	"fmt"
	"net"
	"sync"
	"time"
	"wildgrowth/bot/internal/observability"
)

// ProbeStatus represents the current status of a probe
type ProbeStatus int

const (
	// ProbeStatusNotReady indicates the probe is not ready to serve traffic
	ProbeStatusNotReady ProbeStatus = iota
	// ProbeStatusReady indicates the probe is ready and healthy
	ProbeStatusReady
	// ProbeStatusFailed indicates the probe has failed
	ProbeStatusFailed
)

// String returns a string representation of the probe status
func (s ProbeStatus) String() string {
	switch s {
	case ProbeStatusNotReady:
		return "NOT_READY"
	case ProbeStatusReady:
		return "READY"
	case ProbeStatusFailed:
		return "FAILED"
	default:
		return "UNKNOWN"
	}
}

// HealthProbe defines the common interface for all health probes
type HealthProbe interface {
	Start(ctx context.Context) error
	Stop() error
	Name() string
	GetStatus() ProbeStatus
	MarkReady()
	MarkFailed()
}

// Probe represents a generic health check probe
type Probe struct {
	HealthProbe

	name     string
	port     int
	status   ProbeStatus
	mu       sync.RWMutex
	listener net.Listener
	logger   *observability.LogSink
}

// NewProbe creates a new probe instance
func NewProbe(name string, port int, logger *observability.LogSink) *Probe {
	return &Probe{
		name:   name,
		port:   port,
		status: ProbeStatusNotReady,
		logger: logger,
	}
}

// SetStatus updates the probe status thread-safely
func (p *Probe) SetStatus(status ProbeStatus) {
	p.mu.Lock()
	defer p.mu.Unlock()

	oldStatus := p.status
	p.status = status

	if oldStatus == status {
		return
	}

	p.logger.Info("Probe %s status changed from %s to %s", p.name, oldStatus.String(), status.String())
}

// GetStatus returns the current probe status thread-safely
func (p *Probe) GetStatus() ProbeStatus {
	p.mu.RLock()
	defer p.mu.RUnlock()

	return p.status
}

// Start begins listening on the probe's TCP port and handles incoming connections
func (p *Probe) Start(ctx context.Context) error {
	addr := fmt.Sprintf(":%d", p.port)
	listener, err := net.Listen("tcp", addr)
	if err != nil {
		return fmt.Errorf("failed to start %s probe on port %d: %w", p.name, p.port, err)
	}

	p.listener = listener
	p.logger.Info("%s probe started on port %d", p.name, p.port)
	go p.acceptConnections(ctx)

	return nil
}

// Stop gracefully stops the probe
func (p *Probe) Stop() error {
	if p.listener == nil {
		return nil
	}

	p.logger.Info("Stopping %s probe", p.name)
	return p.listener.Close()
}

// acceptConnections handles incoming probe connections
func (p *Probe) acceptConnections(ctx context.Context) {
	for {
		select {
		case <-ctx.Done():
			p.logger.Info("%s probe context cancelled, stopping accept loop", p.name)
			return
		default:
			if tcpListener, ok := p.listener.(*net.TCPListener); ok {
				err := tcpListener.SetDeadline(time.Now().Add(1 * time.Second))
				if err != nil {
					p.logger.Warn("Failed to set deadline on tcp listener")
				}
			}

			conn, err := p.listener.Accept()
			if err != nil {
				var netErr net.Error
				if errors.As(err, &netErr) && netErr.Timeout() {
					continue
				}

				select {
				case <-ctx.Done():
					return
				default:
					p.logger.Error(err, "%s probe failed to accept connection: %v", p.name, err)
					continue
				}
			}

			go p.handleConnection(conn)
		}
	}
}

// handleConnection processes a single probe connection
func (p *Probe) handleConnection(conn net.Conn) {
	defer func(conn net.Conn) {
		err := conn.Close()
		if err != nil {
			p.logger.Error(err, "%s probe failed to close connection: %v", p.name, err)
		}
	}(conn)

	err := conn.SetDeadline(time.Now().Add(5 * time.Second))
	if err != nil {
		return
	}

	var response string
	switch p.GetStatus() {
	case ProbeStatusReady:
		response = "OK\n"
	case ProbeStatusNotReady:
		response = "NOT_READY\n"
	case ProbeStatusFailed:
		response = "FAILED\n"
	default:
		response = "UNKNOWN\n"
	}

	_, err = conn.Write([]byte(response))
	if err != nil {
		p.logger.Error(err, "%s probe failed to write response: %v", p.name, err)
		return
	}

	p.logger.Info("%s probe responding with status: %s", p.name, response)
}

// Name returns the probe name
func (p *Probe) Name() string {
	return p.name
}
