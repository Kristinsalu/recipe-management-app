# Define base image
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine3.20 AS builder

# Copy project files
WORKDIR /source
COPY ./*.csproj .

# Restore
RUN dotnet restore

# Copy all source code
COPY . .

# Publish
WORKDIR /source
RUN dotnet publish "backend.csproj" -c Release -o /publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine3.20
WORKDIR /app

RUN addgroup -S runner && adduser -S runner -G runner
RUN mkdir -p /app/public && \
    chown -R runner:runner /app/public
ENV IMAGES_FOLDER=/app/public/images

COPY --from=builder /publish .

EXPOSE 8080

USER runner
ENTRYPOINT ["dotnet", "backend.dll"]
