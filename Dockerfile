# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files
COPY CarDealership.sln ./
COPY src/CarDealership.API/CarDealership.API.csproj src/CarDealership.API/
COPY src/CarDealership.Core/CarDealership.Core.csproj src/CarDealership.Core/
COPY src/CarDealership.Infrastructure/CarDealership.Infrastructure.csproj src/CarDealership.Infrastructure/

# Restore dependencies
RUN dotnet restore

# Copy all source files
COPY . .

# Build the application
WORKDIR /src/src/CarDealership.API
RUN dotnet build -c Release -o /app/build

# Publish the application
FROM build AS publish
WORKDIR /src/src/CarDealership.API
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Create logs directory
RUN mkdir -p /app/logs

# Copy published application
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Run the application
ENTRYPOINT ["dotnet", "CarDealership.API.dll"]

