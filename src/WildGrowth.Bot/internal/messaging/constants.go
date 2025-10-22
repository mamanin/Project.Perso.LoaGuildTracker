package messaging

const (
	RegisterDiscordServerEventName  = "RegisterDiscordServer"  // RegisterDiscordServerEventName is the event name for discord server registration
	RegisterDiscordChannelEventName = "RegisterDiscordChannel" // RegisterDiscordChannelEventName is the event name for discord channel registration
	ErrorEventName                  = "Error"                  // ErrorEventName is the event name for error events
)

const (
	BadRequestErrorDefaultMessage     = "The command was malformed. Check your input and try again."
	ForbiddenErrorDefaultMessage      = "You do not have permission to perform this action."
	NotFoundErrorDefaultMessage       = "The requested resource could not be found."
	InternalServerErrorDefaultMessage = "An internal error occurred while processing your command. Please try again later."
)
