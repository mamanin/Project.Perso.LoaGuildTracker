FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
ARG BUILD_CONFIGURATION=Release
# Application version number, can be overridden by CI/CD pipeline (--build-arg VERSION=X.Y.Z)
ARG VERSION=1.0.0
# Optional suffix for pre-release versions (alpha, beta, rc1, etc.)
ARG VERSION_SUFFIX=alpha
# .NET Assembly version in the format Major.Minor.Build.Revision
ARG ASSEMBLY_VERSION=1.0.0.0
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/WildGrowth.Api/WildGrowth.Api.csproj", "src/WildGrowth.Api/"]
COPY ["src/WildGrowth.AccessManagement/WildGrowth.AccessManagement.csproj", "src/WildGrowth.AccessManagement/"]
COPY ["src/WildGrowth.Application/WildGrowth.Application.csproj", "src/WildGrowth.Application/"]
COPY ["src/WildGrowth.BusinessEvents/WildGrowth.BusinessEvents.csproj", "src/WildGrowth.BusinessEvents/"]
COPY ["src/WildGrowth.Configuration/WildGrowth.Configuration.csproj", "src/WildGrowth.Configuration/"]
COPY ["src/WildGrowth.Domain/WildGrowth.Domain.csproj", "src/WildGrowth.Domain/"]
COPY ["src/WildGrowth.Infrastructure/WildGrowth.Infrastructure.csproj", "src/WildGrowth.Infrastructure/"]
RUN dotnet restore "src/WildGrowth.Api/WildGrowth.Api.csproj"

COPY . .
WORKDIR "/src/src/WildGrowth.Api"
RUN dotnet build "WildGrowth.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WildGrowth.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WildGrowth.Api.dll"]
