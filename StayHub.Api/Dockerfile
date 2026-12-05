# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# Force the SDK to run natively on the GitHub Actions host platform (amd64) for maximum speed
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
ARG TARGETARCH
WORKDIR /src

# Copy project files first to preserve restore-layer caching
COPY ["StayHub.Api/*.csproj", "StayHub.Api/"]
COPY ["StayHub.Application/*.csproj", "StayHub.Application/"]
COPY ["StayHub.Domain/*.csproj", "StayHub.Domain/"]
COPY ["StayHub.Infrastructure/*.csproj", "StayHub.Infrastructure/"]

# Restore dependencies using native cross-compilation flags (-a $TARGETARCH)
RUN dotnet restore "StayHub.Api/StayHub.Api.csproj" -a $TARGETARCH

# Copy remaining source code
COPY . .

# Build and publish using native cross-compilation flags (-a $TARGETARCH)
WORKDIR /src/StayHub.Api
ARG SIXLABORS_LICENSE_KEY=""
RUN if [ -n "$SIXLABORS_LICENSE_KEY" ]; then printf '%s' "$SIXLABORS_LICENSE_KEY" > /src/sixlabors.lic; fi && \
    dotnet publish "./StayHub.Api.csproj" \
    -c $BUILD_CONFIGURATION \
    -a $TARGETARCH \
    -o /app/publish \
    /p:UseAppHost=false \
    --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build --chown=$APP_UID:$APP_UID /app/publish .
ENTRYPOINT ["dotnet", "StayHub.Api.dll"]