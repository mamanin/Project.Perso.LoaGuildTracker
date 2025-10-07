package health

import (
	"github.com/bwmarrin/discordgo"
)

// IHealthChecker defines the interface for checking application health
type IHealthChecker interface {
	IsHealthy() bool
}

// BotHealthChecker checks the health of a Discord bot
type BotHealthChecker struct {
	session *discordgo.Session
}

// NewBotHealthChecker creates a new Discord bot health checker
func NewBotHealthChecker(session *discordgo.Session) *BotHealthChecker {
	return &BotHealthChecker{
		session: session,
	}
}

// IsHealthy checks if the Discord bot is healthy
func (hc *BotHealthChecker) IsHealthy() bool {
	if hc.session == nil {
		return false
	}

	return hc.session.StateEnabled
}
