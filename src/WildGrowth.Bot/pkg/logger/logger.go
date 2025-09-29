package logger

import (
	"fmt"
	"log"
	"os"
	"time"
)

// LogLevel represents the severity of the log message
type LogLevel int

// Log levels
const (
	DEBUG LogLevel = iota
	INFO
	WARN
	ERROR
)

// String returns the string representation of the LogLevel
func (l LogLevel) String() string {
	switch l {
	case DEBUG:
		return "DEBUG"
	case INFO:
		return "INFO"
	case WARN:
		return "WARN"
	case ERROR:
		return "ERROR"
	default:
		return "UNKNOWN"
	}
}

// Logger provides logger
type Logger struct {
	level  LogLevel
	logger *log.Logger
}

// New creates a new Logger instance with the specified log level
func New(level LogLevel) *Logger {
	logger := log.New(os.Stdout, "", 0)

	return &Logger{
		level:  level,
		logger: logger,
	}
}

// formatMessage formats the log message with timestamp and level
func (l *Logger) formatMessage(level LogLevel, message string) string {
	timestamp := time.Now().Format("2006-01-02 15:04:05")
	return fmt.Sprintf("[%s] %s: %s", timestamp, level.String(), message)
}

// shouldLog checks if the message should be logged based on the current log level
func (l *Logger) shouldLog(level LogLevel) bool {
	return level >= l.level
}

// Debug logs the message at DEBUG level
func (l *Logger) Debug(format string, args ...interface{}) {
	if !l.shouldLog(DEBUG) {
		return
	}

	message := fmt.Sprintf(format, args...)
	l.logger.Println(l.formatMessage(DEBUG, message))
}

// Info logs the message at INFO level
func (l *Logger) Info(format string, args ...interface{}) {
	if !l.shouldLog(INFO) {
		return
	}

	message := fmt.Sprintf(format, args...)
	l.logger.Println(l.formatMessage(INFO, message))
}

// Warn logs the message at WARN level
func (l *Logger) Warn(format string, args ...interface{}) {
	if !l.shouldLog(WARN) {
		return
	}

	message := fmt.Sprintf(format, args...)
	l.logger.Println(l.formatMessage(WARN, message))
}

// Error logs the message at ERROR level
func (l *Logger) Error(format string, args ...interface{}) {
	if !l.shouldLog(ERROR) {
		return
	}

	message := fmt.Sprintf(format, args...)
	l.logger.Println(l.formatMessage(ERROR, message))
}

// Fatal logs the message at ERROR level and then exits the application
func (l *Logger) Fatal(format string, args ...interface{}) {
	message := fmt.Sprintf(format, args...)
	l.logger.Println(l.formatMessage(ERROR, message))
	os.Exit(1)
}
