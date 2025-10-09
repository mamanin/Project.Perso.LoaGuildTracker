package health

import (
	"github.com/bwmarrin/discordgo"
)

// TODO: refacto with a session package
// => as the IdentityCredentials override the session from discord package
// => then implement the isHealthy method based on the overridden session

// BotHealth defines the interface for checking application health.
type BotHealth interface {
	IsHealthy() bool
}

// BotHealthChecker checks the health of a Discord bot.
type BotHealthChecker struct {
	session *discordgo.Session
}

// NewBotHealthChecker creates a new Discord bot health checker.
func NewBotHealthChecker(s *discordgo.Session) *BotHealthChecker {
	return &BotHealthChecker{
		session: s,
	}
}

// IsHealthy checks if the Discord bot is healthy.
func (hc *BotHealthChecker) IsHealthy() bool {
	if hc.session == nil {
		return false
	}

	return hc.session.StateEnabled
}
