package probes

import (
	"context"
	"wildgrowth/bot/internal/observability"
)

// StartupProbe represents a probe that checks if the application has started successfully
type StartupProbe struct {
	*Probe
}

// NewStartupProbe creates a new startup probe
func NewStartupProbe(logger *observability.LogSink) *StartupProbe {
	return &StartupProbe{
		Probe: NewProbe("StartUp", 8080, logger),
	}
}

// Start begins the startup probe
func (sp *StartupProbe) Start(ctx context.Context) error {
	sp.SetStatus(ProbeStatusNotReady)
	return sp.Probe.Start(ctx)
}

// MarkReady marks the startup probe as ready
func (sp *StartupProbe) MarkReady() {
	sp.SetStatus(ProbeStatusReady)
}

// MarkFailed marks the startup probe as failed
func (sp *StartupProbe) MarkFailed() {
	sp.SetStatus(ProbeStatusFailed)
}
