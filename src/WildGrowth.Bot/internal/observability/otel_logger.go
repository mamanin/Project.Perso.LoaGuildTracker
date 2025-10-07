package observability

import (
	"context"
	"fmt"
	"os"
	"strings"
	"time"

	"go.opentelemetry.io/otel/attribute"
	"go.opentelemetry.io/otel/exporters/otlp/otlplog/otlploggrpc"
	"go.opentelemetry.io/otel/log"
	"go.opentelemetry.io/otel/log/global"
	sdklog "go.opentelemetry.io/otel/sdk/log"
	"go.opentelemetry.io/otel/sdk/resource"
	semconv "go.opentelemetry.io/otel/semconv/v1.37.0"
)

const (
	OtelExporterOtelEndpointKey = "OTEL_EXPORTER_OTLP_ENDPOINT"
	OtelServiceNameKey          = "OTEL_SERVICE_NAME"
	OtelServiceVersionKey       = "OTEL_SERVICE_VERSION"
	OtelEnabled                 = "OTEL_ENABLED"
)

// LogSink represents a logging sink with OpenTelemetry integration.
type LogSink struct {
	config   logConfig
	provider log.LoggerProvider
	logger   log.Logger
	ctx      context.Context
}

// logConfig holds configuration for the OpenTelemetry logger.
type logConfig struct {
	// otelEnabled indicates whether OpenTelemetry logging is enabled (used for local testing).
	otelEnabled    bool
	endpoint       string
	serviceName    string
	serviceVersion string
}

// NewOtelLogger initializes an OpenTelemetry logger for logs only, using environment variables.
func NewOtelLogger(ctx context.Context) (*LogSink, error) {
	config, err := loadConfig()
	if err != nil {
		return nil, fmt.Errorf("failed to load config file: %w", err)
	}

	res, err := resource.New(ctx,
		resource.WithAttributes(
			attribute.String("service.name", config.serviceName),
			attribute.String("service.version", config.serviceVersion),
		),
	)
	if err != nil {
		return nil, fmt.Errorf("failed to create resource: %w", err)
	}

	exporter, err := otlploggrpc.New(ctx,
		otlploggrpc.WithEndpoint(config.endpoint),
		otlploggrpc.WithInsecure(),
	)
	if err != nil {
		return nil, fmt.Errorf("failed to create OTLP log exporter: %w", err)
	}

	provider := sdklog.NewLoggerProvider(
		sdklog.WithProcessor(sdklog.NewBatchProcessor(exporter)),
		sdklog.WithResource(res),
	)

	logger := provider.Logger(config.serviceName)
	logger.Enabled(ctx, log.EnabledParameters{Severity: log.SeverityInfo})

	global.SetLoggerProvider(provider)

	return &LogSink{
		config:   config,
		provider: provider,
		logger:   logger,
		ctx:      ctx,
	}, nil
}

func loadConfig() (logConfig, error) {
	endpoint := os.Getenv(OtelExporterOtelEndpointKey)
	serviceName := os.Getenv(OtelServiceNameKey)
	serviceVersion := os.Getenv(OtelServiceVersionKey)
	otelEnabled := os.Getenv(OtelEnabled)

	if strings.TrimSpace(endpoint) == "" {
		return logConfig{}, fmt.Errorf("environment variable %s is required but not set", OtelExporterOtelEndpointKey)
	}

	if strings.TrimSpace(serviceName) == "" {
		return logConfig{}, fmt.Errorf("environment variable %s is required but not set", OtelServiceNameKey)
	}

	return logConfig{
		endpoint:       endpoint,
		serviceName:    serviceName,
		serviceVersion: serviceVersion,
		otelEnabled:    otelEnabled == "true",
	}, nil
}

// emit logs a message with the specified severity level.
func (ls *LogSink) emit(severity log.Severity, err error, format string, args ...interface{}) {
	var record log.Record

	message := fmt.Sprintf(format, args...)
	timedMessage := fmt.Sprintf("[%s] %s", time.Now().Format("2006-01-02 15:04:05"), message)

	record.SetBody(log.StringValue(timedMessage))
	record.SetSeverity(severity)

	if err != nil {
		record.AddAttributes(log.String(string(semconv.ExceptionMessageKey), err.Error()))
	}

	if !ls.config.otelEnabled {
		fmt.Printf("%s -> %s\n", severity.String(), timedMessage)
		return
	}

	ls.logger.Emit(ls.ctx, record)
}

func (ls *LogSink) Debug(format string, args ...interface{}) {
	ls.emit(log.SeverityDebug, nil, format, args...)
}

func (ls *LogSink) Info(format string, args ...interface{}) {
	ls.emit(log.SeverityInfo, nil, format, args...)
}

func (ls *LogSink) Warn(format string, args ...interface{}) {
	ls.emit(log.SeverityWarn, nil, format, args...)
}

func (ls *LogSink) Error(err error, format string, args ...interface{}) {
	ls.emit(log.SeverityError, err, format, args...)
}

func (ls *LogSink) Fatal(err error, format string, args ...interface{}) {
	ls.emit(log.SeverityFatal, err, format, args...)
	os.Exit(1)
}
