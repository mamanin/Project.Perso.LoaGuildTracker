package health

import (
	"context"
	"fmt"
	"sync"

	bothealth "wildgrowth/bot/internal/discord/health"
	"wildgrowth/bot/internal/health/probes"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// Manager manages all health probes in a centralized way.
type Manager struct {
	probes map[string]probes.HealthProbe
	logger observability.Logger
	mu     sync.RWMutex
	ctx    context.Context
	cancel context.CancelFunc
}

// NewManager initializes all health probes.
func NewManager(s *discordgo.Session, log observability.Logger) (*Manager, error) {
	log.Info("Initializing health checks...")

	startup := createStartupProbe(log)
	readiness := createReadinessProbe(s, log)

	ctx, cancel := context.WithCancel(context.Background())

	return &Manager{
		probes: map[string]probes.HealthProbe{
			startup.Name():   startup,
			readiness.Name(): readiness,
		},
		logger: log,
		mu:     sync.RWMutex{},
		ctx:    ctx,
		cancel: cancel,
	}, nil
}

// createStartupProbe creates and returns a startup probe.
func createStartupProbe(log observability.Logger) probes.HealthProbe {
	return probes.NewStartupProbe(log)
}

// createReadinessProbe creates and returns a readiness probe.
func createReadinessProbe(s *discordgo.Session, log observability.Logger) probes.HealthProbe {
	healthChecker := bothealth.NewBotHealthChecker(s)
	return probes.NewReadinessProbe(healthChecker, log)
}

// StartProbes starts all health probes.
func (hm *Manager) StartProbes() error {
	hm.mu.RLock()
	defer hm.mu.RUnlock()

	hm.logger.Info("Starting all health probes...")

	var errors []error

	for _, probe := range hm.probes {
		if err := probe.Start(hm.ctx); err != nil {
			errors = append(errors, fmt.Errorf("failed to start probe %s: %w", probe.Name(), err))
		}
	}

	if len(errors) > 0 {
		err := hm.stopAllProbes()
		if err != nil {
			return fmt.Errorf("failed to start and stop %d probe(s): %v", len(errors), errors)
		}
		return fmt.Errorf("failed to start %d probe(s): %v", len(errors), errors)
	}

	hm.logger.Info("All health probes started successfully")
	return nil
}

// StopProbes gracefully stops all health probes.
func (hm *Manager) StopProbes() error {
	hm.mu.Lock()
	defer hm.mu.Unlock()

	hm.logger.Info("Stopping all health probes...")
	hm.cancel()

	return hm.stopAllProbes()
}

// stopAllProbes is an internal method to stop all probes (caller must hold lock).
func (hm *Manager) stopAllProbes() error {
	var errors []error

	for _, probe := range hm.probes {
		if err := probe.Stop(); err != nil {
			errors = append(errors, fmt.Errorf("failed to stop probe %s: %w", probe.Name(), err))
		}
	}

	if len(errors) > 0 {
		return fmt.Errorf("failed to stop %d probe(s): %v", len(errors), errors)
	}

	hm.logger.Info("All health probes stopped successfully")
	return nil
}

// MarkProbeAs marks a specific probe as ready or failed based on the provided status.
func (hm *Manager) MarkProbeAs(name string, s probes.ProbeStatus) error {
	hm.mu.RLock()
	defer hm.mu.RUnlock()

	probe, ok := hm.probes[name]
	if !ok {
		return fmt.Errorf("probe %s not found", name)
	}

	switch s {
	case probes.ProbeStatusNotReady:
		return nil
	case probes.ProbeStatusReady:
		probe.SetReady()
	case probes.ProbeStatusFailed:
		probe.SetFailed()
	}
	return nil
}
