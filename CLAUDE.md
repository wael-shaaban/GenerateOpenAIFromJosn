# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run Commands

```bash
# Build the project
dotnet build GenerateOpenAIFromJosn/GenerateOpenAIFromJosn.csproj

# Run the application
dotnet run --project GenerateOpenAIFromJosn/GenerateOpenAIFromJosn.csproj

# Run with specific profile (http or https)
dotnet run --project GenerateOpenAIFromJosn/GenerateOpenAIFromJosn.csproj --launch-profile https

# Docker build and run
docker build -t generateopenaifromjson .
docker run -p 8080:8080 -p 8081:8081 generateopenaifromjson
```

## Project Overview

This is a .NET 10 ASP.NET Core Web API project demonstrating OpenAPI integration. The project uses `Microsoft.AspNetCore.OpenApi` for automatic OpenAPI specification generation.

## Key Configuration

- **Target Framework**: .NET 10.0
- **OpenAPI endpoint**: Available at `/openapi/v1.json` when running in Development mode (via `app.MapOpenApi()`)
- **Default URLs**:
  - HTTP: `http://localhost:5264`
  - HTTPS: `https://localhost:7269`
- **User Secrets ID**: `fc88eb98-a4c8-4511-b90f-2c82b567593e`

## Architecture

Standard ASP.NET Core Web API structure with controller-based routing:
- `Program.cs` - Application entry point with service configuration
- `Controllers/` - API controllers (route-based with `[controller]` convention)
- Model classes in root namespace
