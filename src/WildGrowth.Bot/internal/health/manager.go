package health

import (
	"context"
	"fmt"
	"sync"

	bothealth "wildgrowth/bot/internal/bot/health"
	"wildgrowth/bot/internal/health/probes"
	"wildgrowth/bot/internal/observability"

	"github.com/bwmarrin/discordgo"
)

// Manager manages all health probes in a centralized way
type Manager struct {
	probes map[string]probes.HealthProbe
	logger *observability.LogSink
	mu     sync.RWMutex
	ctx    context.Context
	cancel context.CancelFunc
}

// NewManager initializes all health probes
func NewManager(discordSession *discordgo.Session, logger *observability.LogSink) (*Manager, error) {
	logger.Info("Initializing health checks...")

	startupProbe := createStartupProbe(logger)
	livenessProbe := createLivenessProbe(discordSession, logger)

	ctx, cancel := context.WithCancel(context.Background())

	return &Manager{
		probes: map[string]probes.HealthProbe{
			startupProbe.Name():  startupProbe,
			livenessProbe.Name(): livenessProbe,
		},
		logger: logger,
		mu:     sync.RWMutex{},
		ctx:    ctx,
		cancel: cancel,
	}, nil
}

// createStartupProbe creates and returns a startup probe
func createStartupProbe(logger *observability.LogSink) probes.HealthProbe {
	return probes.NewStartupProbe(logger)
}

// createLivenessProbe creates and returns a liveness probe
func createLivenessProbe(discordSession *discordgo.Session, logger *observability.LogSink) probes.HealthProbe {
	healthChecker := bothealth.NewBotHealthChecker(discordSession)
	return probes.NewLivenessProbe(healthChecker, logger)
}

// Start starts all health probes
func (hm *Manager) Start() error {
	hm.mu.RLock()
	defer hm.mu.RUnlock()

	hm.logger.Info("Starting all health probes...")

	var startErrors []error

	for _, probe := range hm.probes {
		if err := probe.Start(hm.ctx); err != nil {
			startErrors = append(startErrors, fmt.Errorf("failed to start probe %s: %w", probe.Name(), err))
			hm.logger.Error(err, "Failed to start probe %s: %v", probe.Name(), err)
		} else {
			hm.logger.Info("Started probe: %s", probe.Name())
		}
	}

	if len(startErrors) > 0 {
		err := hm.stopAllProbes()
		if err != nil {
			return fmt.Errorf("failed to start and stop %d probe(s): %v", len(startErrors), startErrors)
		}
		return fmt.Errorf("failed to start %d probe(s): %v", len(startErrors), startErrors)
	}

	hm.logger.Info("All health probes started successfully")
	return nil
}

// Stop gracefully stops all health probes
func (hm *Manager) Stop() error {
	hm.mu.Lock()
	defer hm.mu.Unlock()

	hm.logger.Info("Stopping all health probes...")
	hm.cancel()

	return hm.stopAllProbes()
}

// stopAllProbes is an internal method to stop all probes (caller must hold lock)
func (hm *Manager) stopAllProbes() error {
	var stopErrors []error

	for _, probe := range hm.probes {
		if err := probe.Stop(); err != nil {
			stopErrors = append(stopErrors, fmt.Errorf("failed to stop probe %s: %w", probe.Name(), err))
			hm.logger.Error(err, "Failed to stop probe %s: %v", probe.Name(), err)
		} else {
			hm.logger.Info("Stopped probe: %s", probe.Name())
		}
	}

	if len(stopErrors) > 0 {
		return fmt.Errorf("failed to stop %d probe(s): %v", len(stopErrors), stopErrors)
	}

	hm.logger.Info("All health probes stopped successfully")
	return nil
}

// MarkProbeAs marks a specific probe as ready or failed based on the provided status
func (hm *Manager) MarkProbeAs(name string, status probes.ProbeStatus) error {
	probe := hm.probes[name]
	if probe == nil {
		return fmt.Errorf("probe %s not found", name)
	}

	switch status {
	case probes.ProbeStatusNotReady:
		return nil
	case probes.ProbeStatusReady:
		probe.MarkReady()
	case probes.ProbeStatusFailed:
		probe.MarkFailed()
	}
	return nil
}

// getProbeByName returns a probe by its name, or nil if not found
func (hm *Manager) getProbeByName(name string) probes.HealthProbe {
	hm.mu.RLock()
	defer hm.mu.RUnlock()

	return hm.probes[name]
}
