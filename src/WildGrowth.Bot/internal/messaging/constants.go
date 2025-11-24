package messaging

// Emoji contains a mapping of emoji Unicode characters to their discord representations.
var Emoji = map[rune]string{
	'💥': ":boom:",
	'🔗': ":broken_chain:",
	'💡': ":bulb:",
	'⏳': ":hourglass_flowing_sand:",
	'🔑': ":key:",
	'🔒': ":lock:",
	'🖕': ":middle_finger:",
	'🛑': ":no_entry:",
	'🏓': ":ping_pong:",
	'❓': ":question:",
	'📜': ":scroll:",
	'🥈': ":second_place:",
	'✅': ":white_check_mark:",
}

// EventNames for messaging events.
const (
	RegisterDiscordServerEventName  = "RegisterDiscordServer"  // RegisterDiscordServerEventName is the event name for discord server registration
	RegisterDiscordChannelEventName = "RegisterDiscordChannel" // RegisterDiscordChannelEventName is the event name for discord channel registration
)
