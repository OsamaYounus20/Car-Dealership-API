# Car Dealership Management System

A comprehensive car dealership management system built with .NET 9 ASP.NET Core Web API, featuring role-based access control, OTP authentication, and PostgreSQL database.

## Features

### Core Functionality
- **User Management**: Registration and login with role-based access (Admin/Customer)
- **OTP Authentication**: One-Time Password protection for Login, Register, Purchase Request, and Update Vehicle operations
- **Vehicle Management**: Full CRUD operations for vehicle inventory
- **Purchase Management**: Customer purchase requests and admin sale processing
- **Role-Based Authorization**: Separate access levels for Admin and Customer roles

### Technical Features
- **.NET 9** ASP.NET Core Web API
- **PostgreSQL** database with Entity Framework Core
- **JWT Authentication** with role-based authorization
- **OTP System** with expiration and validation
- **Swagger/OpenAPI** documentation
- **Serilog** logging with file and console sinks
- **Docker** containerization support
- **Input validation** and sanitization
- **Error handling** with global exception middleware
- **Database seeding** with sample data

## Prerequisites

- .NET 9 SDK


## Getting Started

### Option 1: Using Docker Compose

1. **Clone the repository and navigate to the project directory**

2. **Start the containers:**
   ```bash
   docker-compose up -d
   ```
   This will:
   - Start PostgreSQL database container
   - Build and start the API container
   - **Automatically create database schema** 
   - **Automatically seed data** on first startup (admin user + 10 vehicles)


3. **Check the logs to verify migrations and seeding:**
   ```bash
   docker-compose logs api
   ```

4. **Verify the containers are running:**
   ```bash
   docker-compose ps
   ```

5. **Access the API:**
   - API: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`

## Default Credentials

After seeding, the following admin user is created:
- **Email**: `admin@dealership.com`
- **Password**: `Admin@123`
- **Role**: `Admin`

## API Endpoints

### Authentication & OTP

#### Request OTP
```
POST /api/otp/request
Body: { "email": "user@example.com", "purpose": "Login" }
```
**Purposes**: `Login`, `Register`, `PurchaseRequest`, `UpdateVehicle`

#### Register
```
POST /api/auth/register
Body: {
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePass123",
  "role": "Customer",
  "otpCode": "123456"
}
```

#### Login
```
POST /api/auth/login
Body: {
  "email": "admin@dealership.com",
  "password": "Admin@123",
  "otpCode": "123456"
}
```

#### Get Current User
```
GET /api/auth/me
Headers: Authorization: Bearer {token}
```

### Vehicles (Customer & Admin)

#### Get All Vehicles (with filtering)
```
GET /api/vehicles?make=Toyota&minYear=2020&maxPrice=30000
Headers: Authorization: Bearer {token}
```

#### Get Vehicle by ID
```
GET /api/vehicles/{id}
Headers: Authorization: Bearer {token}
```

### Vehicles (Admin Only)

#### Add Vehicle
```
POST /api/vehicles
Headers: Authorization: Bearer {token}
Body: {
  "make": "Toyota",
  "model": "Camry",
  "year": 2024,
  "price": 28500.00,
  "color": "Silver",
  "mileage": 0,
  "chassis": "1HGBH41JXMN109186",
  "description": "New car"
}
```

#### Get Vehicle by ID
```
GET /api/vehicles/{id}
Headers: Authorization: Bearer {token}
```

#### Update Vehicle (requires OTP)
```
PUT /api/vehicles/{id}
Headers: Authorization: Bearer {token}
Body: {
  "price": 27000.00,
  "otpCode": "123456"
}
```

#### Delete Vehicle
```
DELETE /api/vehicles/{id}
Headers: Authorization: Bearer {token}
```

### Purchases (Customer)

#### Create Purchase Request (requires OTP)
```
POST /api/purchases/request
Headers: Authorization: Bearer {token}
Body: {
  "vehicleId": 1,
  "otpCode": "123456"
}
```

#### Get Purchase by ID
```
GET /api/purchases/{id}
Headers: Authorization: Bearer {token}
```

#### Get Purchase History
```
GET /api/purchases/history
Headers: Authorization: Bearer {token}
```

### Purchases (Admin)

#### Get All Pending Purchases
```
GET /api/purchases/pending
Headers: Authorization: Bearer {token}
```

#### Process Sale
```
POST /api/purchases/process
Headers: Authorization: Bearer {token}
Body: {
  "purchaseId": 1
}
```

### Customers (Admin Only)

#### Get All Customers
```
GET /api/customers
Headers: Authorization: Bearer {token}
```

## OTP Flow

1. **Request OTP**: Call `/api/otp/request` with email and purpose
2. **Check Console**: OTP code is displayed in the console (simulated delivery)
3. **Use OTP**: Include the OTP code in the protected operation request
4. **OTP Expiration**: OTPs expire after 10 minutes
5. **One-Time Use**: Each OTP can only be used once

## Project Structure

```
CarDealership/
├── src/
│   ├── CarDealership.API/          # Web API project
│   │   ├── Controllers/            # API controllers
│   │   ├── Middleware/             # Custom middleware
│   │   └── Program.cs              # Application entry point
│   ├── CarDealership.Core/         # Domain layer
│   │   ├── Entities/               # Domain entities
│   │   ├── DTOs/                   # Data transfer objects
│   │   └── Interfaces/             # Service and repository interfaces
│   └── CarDealership.Infrastructure/ # Infrastructure layer
│       ├── Data/                   # DbContext and migrations
│       ├── Repositories/           # Data access implementations
│       └── Services/               # Business logic implementations
├── Dockerfile
├── docker-compose.yml
└── README.md
```

## Design Decisions

### Architecture
- **Layered Architecture**: Separation of concerns with Core, Infrastructure, and API layers
- **Repository Pattern**: Abstraction of data access logic
- **Dependency Injection**: Loose coupling and testability

### Security
- **JWT Tokens**: Stateless authentication with role-based claims
- **OTP Protection**: Additional security layer for sensitive operations
- **Password Hashing**: BCrypt for secure password storage
- **Input Validation**: Data annotations and model validation

### Database
- **PostgreSQL**: Robust relational database with excellent .NET support
- **Entity Framework Core**: ORM for database operations
- **Code-First Migrations**: Database schema management

### Error Handling
- **Global Exception Middleware**: Centralized error handling
- **Structured Logging**: Serilog for comprehensive logging
- **HTTP Status Codes**: Appropriate status codes for different error types

### OTP Implementation
- **6-Digit Codes**: Random numeric codes
- **10-Minute Expiration**: Time-limited validity
- **One-Time Use**: Codes are marked as used after validation
- **Purpose-Based**: Different OTPs for different operations
- **Console Simulation**: OTPs displayed in console (as per requirements)

## Logging

Logs are written to:
- **Console**: Real-time log output
- **File**: `logs/cardealership-{date}.txt` (daily rolling)

## Configuration

Key configuration settings in `appsettings.json`:
- **ConnectionStrings**: Database connection
- **JwtSettings**: JWT token configuration
- **Serilog**: Logging configuration


## Assumptions & Design Decisions

### Current Implementation Assumptions

1. **OTP Delivery**: OTP codes are simulated via console output. No actual SMS/Email integration is implemented. In production, this should be replaced with real notification services (Twilio, SendGrid, etc.).

2. **Database Schema**: The application uses `EnsureCreated()` to automatically create the database schema on startup.

3. **Authentication**: 
   - JWT tokens expire after 24 hours (configurable in `appsettings.json`)
   - OTP codes expire after 10 minutes
   - One active OTP per email per purpose at a time

4. **Data Validation**:
   - Vehicle VIN (chassis number) must be unique
   - Email addresses must be unique
   - Usernames must be unique

5. **Purchase Flow**:
   - Purchase requests are processed sequentially (one at a time)
   - No payment processing integration - only purchase request tracking
   - Vehicle availability is a simple boolean flag

6. **User Roles**: Only two roles are supported: `Admin` and `Customer`. No intermediate roles or permissions granularity.

7. **Data Management**:
   - No soft deletes - vehicles are permanently removed when deleted
   - No audit logging of data changes
   - No version history for vehicle updates

8. **API Features**:
   - No pagination implemented for list endpoints (returns all results)
   - No advanced search - only basic filtering by predefined fields
   - No rate limiting implemented

9. **Security**:
   - Password reset functionality is not implemented
   - No email verification for new registrations
   - No account lockout after failed login attempts

10. **Configuration**:
    - JWT secret key is stored in `appsettings.json` (should use secure storage in production)
    - Database connection string is in configuration files (should use environment variables or secret management)


## Notes

- OTP delivery is simulated via console output as per requirements
- In production, integrate with SMS/Email services for actual OTP delivery
- JWT secret key should be stored securely (e.g., Azure Key Vault, environment variables)
- Database migrations run automatically on application startup
- Logs directory is created automatically

