#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
ARG BUILD_CONFIGURATION=Release
# Arguments override by CI/CD pipeline
ARG VERSION=1.0.0
ARG VERSION_SUFFIX=alpha
ARG ASSEMBLY_VERSION=1.0.0.0
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY ["src/WildGrowth.Api/WildGrowth.Api.csproj", "src/WildGrowth.Api/"]
COPY ["src/WildGrowth.AccessManagement/WildGrowth.AccessManagement.csproj", "src/WildGrowth.AccessManagement/"]
COPY ["src/WildGrowth.Application/WildGrowth.Application.csproj", "src/WildGrowth.Application/"]
COPY ["src/WildGrowth.BusinessEvents/WildGrowth.BusinessEvents.csproj", "src/WildGrowth.BusinessEvents/"]
COPY ["src/WildGrowth.Domain/WildGrowth.Domain.csproj", "src/WildGrowth.Domain/"]
COPY ["src/WildGrowth.Infrastructure/WildGrowth.Infrastructure.csproj", "src/WildGrowth.Infrastructure/"]
RUN dotnet restore "src/WildGrowth.Api/WildGrowth.Api.csproj"

COPY . .
WORKDIR "/src/src/WildGrowth.Api"
RUN dotnet build "WildGrowth.Api.csproj" \
    -c "$BUILD_CONFIGURATION" \
    -o /app/build \
    /p:AssemblyVersion="$ASSEMBLY_VERSION"

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# Arguments override by CI/CD pipeline
ARG ASSEMBLY_VERSION=1.0.0.0
RUN dotnet publish "WildGrowth.Api.csproj" \
	-c "$BUILD_CONFIGURATION" \
	-o /app/publish \
	/p:UseAppHost=false \
	/p:AssemblyVersion="$ASSEMBLY_VERSION"

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WildGrowth.Api.dll"]
