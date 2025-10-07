package probes

import (
	"context"
	"time"

	bothealth "wildgrowth/bot/internal/bot/health"
	"wildgrowth/bot/internal/observability"
)

// LivenessProbe represents a probe that continuously checks if the application is alive and healthy
type LivenessProbe struct {
	*Probe

	healthChecker bothealth.IHealthChecker
	checkInterval time.Duration
	stopChan      chan struct{}
}

// NewLivenessProbe creates a new liveness probe
func NewLivenessProbe(healthChecker bothealth.IHealthChecker, logger *observability.LogSink) *LivenessProbe {
	return &LivenessProbe{
		Probe:         NewProbe("Liveness", 8081, logger),
		healthChecker: healthChecker,
		checkInterval: 3 * time.Second, // Initial check interval
		stopChan:      make(chan struct{}),
	}
}

// Start begins the liveness probe and starts the health checking routine
func (lp *LivenessProbe) Start(ctx context.Context) error {
	if err := lp.Probe.Start(ctx); err != nil {
		return err
	}

	go lp.healthCheckRoutine(ctx)
	return nil
}

// Stop gracefully stops the liveness probe
func (lp *LivenessProbe) Stop() error {
	close(lp.stopChan)
	return lp.Probe.Stop()
}

// healthCheckRoutine continuously checks the health of the application
func (lp *LivenessProbe) healthCheckRoutine(ctx context.Context) {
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

// performHealthCheck performs a single health check
func (lp *LivenessProbe) performHealthCheck() {
	if lp.healthChecker == nil {
		lp.MarkFailed()
		return
	}

	isHealthy := lp.healthChecker.IsHealthy()

	if isHealthy {
		lp.MarkReady()
	} else {
		lp.MarkFailed()
	}
}

// MarkReady marks the liveness probe as ready and sets the check interval to 30 seconds
func (lp *LivenessProbe) MarkReady() {
	lp.checkInterval = 30 * time.Second
	lp.SetStatus(ProbeStatusReady)
}

// MarkFailed marks the liveness probe as failed
func (lp *LivenessProbe) MarkFailed() {
	lp.SetStatus(ProbeStatusFailed)
}
