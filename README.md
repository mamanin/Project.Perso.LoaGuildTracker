# WildGrowth Application

This document provides instructions on how to run the WildGrowth application and details its configuration.

## How to Run

To run the application locally, navigate to the API project directory and use the following .NET CLI command:

```shell
cd src\WildGrowth.Api
dotnet run --launch-profile https
```
This command will start the application using the HTTPS launch profile. Ensure you are in the `src/WildGrowth.Api` directory before running this command. Do not use Docker for local development as it is intended for production environments only.

## Configuration

The application uses `appsettings.json` for general configuration and `appsettings.Development.json` for environment-specific overrides during development.

### `appsettings.json`

This file contains the base configuration for the application, primarily focused on logging levels and allowed hosts.

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "Microsoft.EntityFrameworkCore": "Warning",
      "Microsoft.Identity.Web": "Warning",
      "Microsoft.Extensions.Configuration": "Warning",
      "Microsoft.Extensions.Diagnostics.HealthChecks": "Warning",
      "Azure": "Warning",
      "OpenTelemetry": "Warning",
      "MediatR": "Warning",
      "FluentValidation": "Warning",
      "WildGrowth": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

**Key Settings:**

*   `Logging`: Configures the verbosity of logs for different parts of the application and framework.
    *   `Default`: The default logging level for all categories.
    *   Specific categories (e.g., `Microsoft.AspNetCore`, `WildGrowth`) can have their log levels overridden.
*   `AllowedHosts`: Specifies which hosts are allowed to access the application. `"*"` means all hosts are allowed.

### `appsettings.Development.json`

This file provides configuration settings that are specific to the development environment. These settings override the values in `appsettings.json` when the application is run with `ASPNETCORE_ENVIRONMENT` set to `Development`.

```json
{
  "AppConfig": {
    "Endpoint": ""
  }
}
```

**Key Settings:**

*   `AppConfig`: Contains settings related to Azure App Configuration.
    *   `Endpoint`: The URL of the Azure App Configuration store used for development. This allows the application to fetch additional configuration values from Azure during development.
