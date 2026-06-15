# Build from the repository root:
# docker build -f src/EventMemory.Api/Dockerfile -t eventmemory-api .

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY EventMemory.slnx ./
COPY src/EventMemory.Domain/EventMemory.Domain.csproj src/EventMemory.Domain/
COPY src/EventMemory.Application/EventMemory.Application.csproj src/EventMemory.Application/
COPY src/EventMemory.Infrastructure/EventMemory.Infrastructure.csproj src/EventMemory.Infrastructure/
COPY src/EventMemory.Api/EventMemory.Api.csproj src/EventMemory.Api/
RUN dotnet restore src/EventMemory.Api/EventMemory.Api.csproj

COPY src/ src/
WORKDIR /src/src/EventMemory.Api
RUN dotnet publish EventMemory.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 CMD curl --fail "http://localhost:${PORT:-8080}/api/health" || exit 1

ENTRYPOINT ["dotnet", "EventMemory.Api.dll"]
