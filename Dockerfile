# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and projects
COPY ["ShippingGateway.sln", "./"]
COPY ["ShippingGateway.Domain/ShippingGateway.Domain.csproj", "ShippingGateway.Domain/"]
COPY ["ShippingGateway.Application/ShippingGateway.Application.csproj", "ShippingGateway.Application/"]
COPY ["ShippingGateway.Infrastructure/ShippingGateway.Infrastructure.csproj", "ShippingGateway.Infrastructure/"]
COPY ["ShippingGateway.Infrastructure.Data/ShippingGateway.Infrastructure.Data.csproj", "ShippingGateway.Infrastructure.Data/"]
COPY ["ShippingGateway.Api/ShippingGateway.Api.csproj", "ShippingGateway.Api/"]
COPY ["ShippingGateway.Web/ShippingGateway.Web.csproj", "ShippingGateway.Web/"]
COPY ["ShippingGateway.Tests/ShippingGateway.Tests.csproj", "ShippingGateway.Tests/"]

# Restore dependencies
RUN dotnet restore "ShippingGateway.sln"

# Copy all source files
COPY . .

# Build the project
WORKDIR "/src/ShippingGateway.Api"
RUN dotnet build "ShippingGateway.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ShippingGateway.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 443

# Create logs directory
RUN mkdir -p /app/logs

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ShippingGateway.Api.dll"]
