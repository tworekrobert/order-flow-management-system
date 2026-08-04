$ErrorActionPreference = "Stop"

Write-Host "==> OrderFlow local launcher" -ForegroundColor Cyan

function Test-CommandAvailable {
    param([string]$Command)
    $null -ne (Get-Command $Command -ErrorAction SilentlyContinue)
}

if (-not (Test-CommandAvailable "docker")) {
    Write-Host "ERROR: Docker is not installed or not available on PATH." -ForegroundColor Red
    Write-Host "Install Docker Desktop: https://www.docker.com/products/docker-desktop/"
    exit 1
}

try {
    docker compose version | Out-Null
} catch {
    Write-Host "ERROR: Docker Compose is not available." -ForegroundColor Red
    Write-Host "Install/update Docker Desktop and try again."
    exit 1
}

Set-Location $PSScriptRoot

if (-not (Test-Path ".env")) {
    Write-Host "==> Creating .env from .env.example"
    Copy-Item ".env.example" ".env"
}

Write-Host "==> Building and starting PostgreSQL, API, Worker and Web UI..."
docker compose up --build -d

Write-Host ""
Write-Host "OrderFlow is running." -ForegroundColor Green
Write-Host "Web UI:       http://localhost:5173"
Write-Host "Swagger:      http://localhost:8080/swagger"
Write-Host "Health live:  http://localhost:8080/health/live"
Write-Host "Health ready: http://localhost:8080/health/ready"
Write-Host ""
Write-Host "Demo accounts, password: Pass123!"
Write-Host "  customer@orderflow.local   Customer"
Write-Host "  warehouse@orderflow.local  WarehouseEmployee"
Write-Host "  manager@orderflow.local    Manager"
Write-Host "  admin@orderflow.local      Administrator"
Write-Host ""
Write-Host "Useful commands:"
Write-Host "  docker compose ps"
Write-Host "  docker compose logs -f api"
Write-Host "  docker compose down"
