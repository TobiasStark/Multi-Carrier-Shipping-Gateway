# Multi-Carrier Shipping Gateway

A .NET 9.0 API for shipping providers with automatic provider selection.

## Quick Start

### 1. Prerequisites

- .NET 9.0 SDK: https://dotnet.microsoft.com/download
- Docker Desktop: https://www.docker.com/products/docker-desktop

### 2. Configure Environment Variables

Copy `.env.example` to `.env` and set your values:

```bash
cp .env.example .env
# Edit .env with your actual values
```

### 3. Start Docker Services

```bash
docker compose up -d
```

This starts:
- SQL Server (Port 1433)
- Redis (Port 6379)
- ShippingGateway API (Port 8080)

### 4. Setup Database

```bash
cd ShippingGateway.Api
dotnet ef database update --project ../ShippingGateway.Infrastructure.Data --startup-project .
```

*(Run only once)*

### 5. Start API Locally

```bash
cd ShippingGateway.Api
dotnet run
```

API runs on: http://localhost:5242

### 6. Start Blazor Web App

```bash
cd ShippingGateway.Web
dotnet run
```

Blazor App runs on: http://localhost:5184

### 7. Test Application

1. Open http://localhost:5184
2. Click on "Create Shipment"
3. Login with any credentials (Demo)
4. Create shipment
5. View data in SSMS under `ShippingGateway` > `Shipments`

## View Database

### With SSMS

1. Open SSMS
2. Server: `localhost,1433`
3. Authentication: SQL Authentication
4. Login: `sa`
5. Password: (Use the password from your .env file or DB_PASSWORD environment variable)
6. Database: `ShippingGateway`
7. Tables > Shipments > "Select Top 1000 Rows"

## Stop Services

```bash
docker compose down
```

## Ports

- API (local): 5242
- Blazor Web: 5184
- SQL Server: 1433
- Redis: 6379
- API (Docker): 8080

## Features

- Multi-Carrier Support
- JWT Authentication
- Database Persistence
- Redis Caching
- Blazor Web Interface
- Polly Resilience Policies
- Structured Logging
- Environment Variable Configuration