package probes

import (
	"context"
	"time"

	bothealth "wildgrowth/bot/internal/discord/health"
	"wildgrowth/bot/internal/observability"
)

const (
	ReadinessProbeName = "Readiness"
)

// ReadinessProbe represents a probe that continuously checks if the application is ready to serve traffic.
type ReadinessProbe struct {
	*Probe

	healthChecker bothealth.BotHealth
	checkInterval time.Duration
	stopChan      chan struct{}
}

// NewReadinessProbe creates a new readiness probe.
func NewReadinessProbe(hc bothealth.BotHealth, log observability.Logger) HealthProbe {
	return &ReadinessProbe{
		Probe:         NewProbe(ReadinessProbeName, 8081, log),
		healthChecker: hc,
		checkInterval: 3 * time.Second, // Initial check interval
		stopChan:      make(chan struct{}, 1),
	}
}

// Start begins the readiness probe and starts the health checking routine.
func (lp *ReadinessProbe) Start(ctx context.Context) error {
	if err := lp.Probe.Start(ctx); err != nil {
		return err
	}

	go lp.healthCheckRoutine(ctx)
	return nil
}

// Stop gracefully stops the readiness probe.
func (lp *ReadinessProbe) Stop() error {
	close(lp.stopChan)
	return lp.Probe.Stop()
}

// healthCheckRoutine continuously checks the health of the application.
func (lp *ReadinessProbe) healthCheckRoutine(ctx context.Context) {
	ticker := time.NewTicker(lp.checkInterval)
	defer ticker.Stop()

	for {
		select {
		case <-ctx.Done():
			return
		case <-lp.stopChan:
			return
		case <-ticker.C:
			lp.performHealthCheck()
		}
	}
}

// performHealthCheck performs a single health check.
func (lp *ReadinessProbe) performHealthCheck() {
	if ok := lp.healthChecker.IsHealthy(); !ok {
		lp.SetFailed()
		return
	}

	lp.SetReady()
}

// SetReady marks the readiness probe as ready and sets the check interval to 1 minute.
func (lp *ReadinessProbe) SetReady() {
	lp.checkInterval = 1 * time.Minute
	lp.SetStatus(ProbeStatusReady)
}

// SetFailed marks the readiness probe as failed.
func (lp *ReadinessProbe) SetFailed() {
	lp.SetStatus(ProbeStatusFailed)
}
