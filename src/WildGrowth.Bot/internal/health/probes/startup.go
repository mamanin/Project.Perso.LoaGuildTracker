package probes

import (
	"context"
	"wildgrowth/bot/internal/observability"
)

const (
	StartupProbeName = "Startup"
)

// StartupProbe represents a probe that checks if the application has started successfully.
type StartupProbe struct {
	*Probe
}

// NewStartupProbe creates a new startup probe.
func NewStartupProbe(log observability.Logger) HealthProbe {
	return &StartupProbe{
		Probe: NewProbe(StartupProbeName, 8080, log),
	}
}

// Start begins the startup probe.
func (sp *StartupProbe) Start(ctx context.Context) error {
	sp.SetStatus(ProbeStatusNotReady)
	return sp.Probe.Start(ctx)
}

// SetReady marks the startup probe as ready.
func (sp *StartupProbe) SetReady() {
	sp.SetStatus(ProbeStatusReady)
}

// SetFailed marks the startup probe as failed.
func (sp *StartupProbe) SetFailed() {
	sp.SetStatus(ProbeStatusFailed)
}
