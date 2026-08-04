#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")"

echo "==> OrderFlow local launcher"

if ! command -v docker >/dev/null 2>&1; then
  echo "ERROR: Docker is not installed or not available on PATH."
  echo "Install Docker Desktop: https://www.docker.com/products/docker-desktop/"
  exit 1
fi

if ! docker compose version >/dev/null 2>&1; then
  echo "ERROR: Docker Compose is not available."
  echo "Install/update Docker Desktop and try again."
  exit 1
fi

if [ ! -f .env ]; then
  echo "==> Creating .env from .env.example"
  cp .env.example .env
fi

echo "==> Building and starting PostgreSQL, API, Worker and Web UI..."
docker compose up --build -d

echo
echo "OrderFlow is running."
echo "Web UI:       http://localhost:5173"
echo "Swagger:      http://localhost:8080/swagger"
echo "Health live:  http://localhost:8080/health/live"
echo "Health ready: http://localhost:8080/health/ready"
echo
echo "Demo accounts, password: Pass123!"
echo "  customer@orderflow.local   Customer"
echo "  warehouse@orderflow.local  WarehouseEmployee"
echo "  manager@orderflow.local    Manager"
echo "  admin@orderflow.local      Administrator"
echo
echo "Useful commands:"
echo "  docker compose ps"
echo "  docker compose logs -f api"
echo "  docker compose down"
