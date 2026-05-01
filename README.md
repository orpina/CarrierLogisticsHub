# Carrier Logistics Hub

## Overview
This is a small logistics management example for managing shipping carriers and generating shipment quotations. 
The solution uses Clean Architecture on the backend (.NET 8+) and signal-based reactive programming on the frontend (Angular 21).

---

## Table of Contents
1. [Quick Start Guide](#quick-start-guide)
2. [Architecture](#architecture)
3. [Key Features](#key-features)
4. [Authentication](#authentication)
5. [API Endpoints](#api-endpoints)
6. [Database](#database)
7. [Running the Application](#running-the-application)
8. [Configuration](#configuration)
9. [Design Patterns](#design-patterns)
10. [**Problem Resolution: Unstable SOAP API**](#problem-resolution-unstable-soap-api) ⭐
11. [Design Patterns & Architecture](#design-patterns--architecture)
12. [Validation Rules](#validation-rules)
13. [Requirements Compliance](#requirements-compliance)
14. [Future Enhancements](#future-enhancements)

---

## Quick Start Guide

### Prerequisites
- ✅ .NET SDK 8.0 or later
- ✅ Node.js 22+ and npm 10+
- ✅ No database installation required (uses in-memory database as requested)

### Start Backend (Terminal 1)
```bash
cd C:\Users\Rafa\source\repos\Challenges\CHALLENGE_NET_ANGULAR
dotnet restore
dotnet run --project CarrierLogisticsHub.Api
```
**Backend URL:** https://localhost:7223  
**Swagger UI:** https://localhost:7223/swagger

### Start Frontend (Terminal 2)
```bash
cd C:\Users\Rafa\source\repos\Challenges\CHALLENGE_NET_ANGULAR\frontend
npm install
npm start
```
**Frontend URL:** http://localhost:4200

### Login Credentials
- We only have one user for development purposes, with fixed credentials:
  - **Username:** `admin`
  - **Password:** `Admin123!`

---

## Architecture

## Solution Structure
```
C:\Users\Rafa\source\repos\Challenges\CHALLENGE_NET_ANGULAR\
├── CarrierLogisticsHub.Api/          # REST API controllers and configuration
├── CarrierLogisticsHub.Application/  # Use cases, DTOs, CQRS handlers, validation
├── CarrierLogisticsHub.Domain/       # Domain entities, interfaces, and business logic
├── CarrierLogisticsHub.Infrastructure/ # Data access, external services, caching
└── frontend/                          # Angular 21 application
    ├── src/
    │   ├── app/
    │   │   ├── core/                  # Guards, Interceptors, Services, Stores
    │   │   ├── features/              # Auth, Carriers, Quotes, Reports
    │   │   ├── layout/                # Header, Main Layout
    │   │   ├── shared/                # Shared components like Snackbar
    │   │   └── app.routes.ts          # Routing configuration
    │   ├── environments/
    │   └── main.ts
    ├── angular.json
    ├── package.json
    └── tsconfig.json
```

### Backend Technology Stack
- **.NET 10** (compatible with .NET 8+)
- **ASP.NET Core Web API** with Swagger/OpenAPI
- **Entity Framework Core** with In-Memory Database
- **MediatR** for CQRS implementation
- **FluentValidation** for input validation
- **AutoMapper 16.1.1** for object mapping
- **JWT Bearer Authentication** for API security
- **Polly** for resilience and retry policies
- **Serilog** for logging

### Frontend Technology Stack
- **Angular 18+** with Standalone Components
- **TypeScript** strict mode
- **Signals** for reactive state management
- **Computed** for derived state
- **Reactive Forms** with validation
- **HTTP Interceptors** for auth and errors
- **Auth Guards** for route protection
- **SCSS** for styling

## Key Features

### Backend Features
1. **Carrier Management**
   - Create, list, and soft-delete carriers
   - Store base rate per pound (USD, precision 18,2)
   - Paginated listing with filtering

2. **Shipment Quote Generation**
   - Create quotes with carrier, ZIP codes, and weight
   - External ZIP code validation (via Zippopotam.us API with Polly retry)
   - Price calculation: `TotalCost = BaseRate × Weight`
   - Idempotency support (5-minute window to prevent duplicates)
   - Quote listing with pagination

3. **Reporting**
   - Monthly summary report grouped by carrier

3. **Authentication & Authorization**
   - JWT Bearer token authentication
   - Fixed development credentials (admin/Admin123!)
   - 8-hour token expiration
   - All endpoints protected except login

4. **Audit & Soft Delete**
   - All entities track: CreatedAt/By, UpdatedAt/By, IsDeleted, DeletedAt/By
   - Global query filters prevent deleted records from appearing
   - Soft delete maintains data integrity

5. **External Integration**
   - ZIP code validation via Zippopotam.us public API
   - DelegatingHandler for correlation IDs and logging
   - Polly retry policies (3 attempts with exponential backoff)
   - Circuit breaker for API resilience
   - In-memory caching (24-hour TTL)

### Frontend Features
1. **Authentication Flow**
   - Login page without pre-filled credentials
   - JWT token storage in localStorage
   - Signal-based auth state management
   - Auto-logout on 401 responses
   - Auth guard for protected routes
   - Snackbar notifications for errors and success messages

2. **Carrier Management**
   - **Carrier List**
     - Paginated table view of all carriers
     - Display carrier name, base rate, status (Active/Inactive)
     - Delete functionality with confirmation
     - Empty state handling
     - Navigation to create form
   - **Create Carrier Form**
     - Carrier name input with validation (min 2 characters)
     - Base rate input ($/lb) with min value validation
     - Active/Inactive checkbox
     - Form validation with error messages
     - Snackbar notifications on success/error

3. **Quote Management**
   - **Create Quote Form**
     - Carrier selection dropdown
     - Origin/Destination ZIP code inputs (5-digit validation)
     - Weight input with min value validation
     - **Real-time cost calculation using `computed` signals**
     - Validation feedback
     - Snackbar notifications for success/error
   - **Quote List**
     - Paginated table view
     - Delete functionality
     - Empty state handling
     - Navigation to create form

4. **Reports Dashboard**
   - Monthly summary cards (Total Revenue, Total Quotes, Active Carriers)
   - Carrier performance table
   - Grouped by carrier name
   - Total cost sum and average weight per carrier

5. **Layout & Navigation**
   - Responsive header with logo and navigation
   - Navigation links: Quotes, Carriers, Reports
   - User menu showing full name
   - Logout button
   - Protected route structure

6. **Modern Angular Features**
   - ✅ **Signals** for reactive state (AuthStore, QuoteStore, CarrierStore)
   - ✅ **Computed** for real-time derived state (estimated cost calculation)
   - ✅ **Standalone Components** (no NgModules)
   - ✅ **Reactive Forms** with validation
   - ✅ **HTTP Interceptors** for Bearer token and error handling
   - ✅ **Auth Guard** for route protection
   - ✅ **TypeScript Strict Mode**
   - ✅ **Snackbar Service** for user notifications

### Data Constraints
- US ZIP codes: 5-digit validation
- Weight in pounds (decimal 18,2)
- Currency in USD (decimal 18,2)
- All timestamps in UTC

## Authentication

The API uses **JWT (JSON Web Token)** authentication to secure endpoints.

### Default Credentials
For development and testing, a fixed user account is configured:
- **Username**: `admin`
- **Password**: `Admin123!`

### How to Authenticate

#### 1. Obtain a JWT Token
Send a POST request to the `/api/auth/login` endpoint:

```bash
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin123!"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "fullName": "System Administrator",
  "username": "admin"
}
```

#### 2. Use the Token for Authenticated Requests
Include the token in the Authorization header:

```bash
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

#### 3. Using Swagger UI
1. Navigate to `/swagger` in your browser
2. Click the **Authorize** button (lock icon) at the top
3. Enter the JWT token (with or without "Bearer " prefix)
4. Click **Authorize**
5. All subsequent API calls from Swagger will include the token

### JWT Token Properties
- **Expiration**: 8 hours from generation
- **Algorithm**: HMAC SHA256
- **Claims**: Name, NameIdentifier, FullName

⚠️ **Security Note**: This implementation uses hardcoded credentials for development only. For production, implement proper user management with hashed passwords and secure key storage.

⚠️ **Important**: All Carriers and Quotes endpoints are protected by JWT authentication. You must include a valid JWT token in the Authorization header to access these endpoints.

## API Endpoints

### Authentication
- `POST /api/auth/login` - Authenticate and obtain JWT token (public)

### Carriers (Protected - Requires JWT)
- `GET /api/Carriers` - List all active carriers (paginated)
- `POST /api/Carriers` - Create new carrier
- `DELETE /api/Carriers/{id}` - Soft delete carrier

### Quotes (Protected - Requires JWT)
- `GET /api/quotes` - List all quotes (paginated)
- `GET /api/quotes/{id}` - Get quote by ID
- `POST /api/quotes` - Create new quote (with idempotency)
- `DELETE /api/quotes/{id}` - Soft delete quote

### Reports (Protected - Requires JWT)
- `GET /api/reports/summary?year={year}&month={month}` - Monthly summary report grouped by carrier

## Database

### In-Memory Database
The application uses **EF Core In-Memory Database** for development and testing. The database is automatically created on application startup.

### Schema
**Carriers Table:**
- Id (Guid, PK)
- Name (nvarchar(200), required)
- BaseRate (decimal(18,2), required)
- IsActive (bit, default true)
- CreatedAt, CreatedBy, UpdatedAt, UpdatedBy, IsDeleted, DeletedAt, DeletedBy

**ShipmentQuotes Table:**
- Id (Guid, PK)
- CarrierId (Guid, FK to Carriers, restrict delete)
- OriginZipCode (nvarchar(5), required)
- DestinationZipCode (nvarchar(5), required)
- Weight (decimal(18,2), required)
- TotalCost (decimal(18,2), required)
- IdempotencyKey (nvarchar(100), unique index)
- CreatedAt, CreatedBy, UpdatedAt, UpdatedBy, IsDeleted, DeletedAt, DeletedBy

**Indexes:**
- Carriers: IsActive, IsDeleted
- ShipmentQuotes: CarrierId, CreatedAt, IsDeleted, IdempotencyKey (unique), composite (OriginZipCode, DestinationZipCode, Weight, CarrierId)

## Running the Application

### Backend Setup

#### Prerequisites
- .NET SDK 8.0 or later
- No database installation required (uses in-memory database)

#### Steps
1. **Navigate to project directory:**
   ```bash
   cd C:\Users\Rafa\source\repos\Challenges\CHALLENGE_NET_ANGULAR
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Run the API:**
   ```bash
   dotnet run --project CarrierLogisticsHub.Api
   ```

4. **Access Swagger UI:**
   Navigate to `https://localhost:5001/swagger` (or the HTTPS port shown in console)

5. **Authenticate:**
   - Click the **Authorize** button in Swagger UI
   - Use username: `admin`, password: `Admin123!`
   - Or use the `/api/auth/login` endpoint to get a JWT token

### Frontend Setup

#### Prerequisites
- Node.js 22+ and npm 10+

#### Steps
1. **Navigate to frontend directory:**
   ```bash
   cd C:\Users\Rafa\source\repos\Challenges\CHALLENGE_NET_ANGULAR\frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Start development server:**
   ```bash
   npm start
   ```

   Or if PATH issues occur:
   ```powershell
   $env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
   npm start
   ```

4. **Access the application:**
   Navigate to `http://localhost:4200`

5. **Login:**
   - Username: `admin`
   - Password: `Admin123!`

### CORS
Configured to allow Angular frontend from `http://localhost:4200` with credentials.

### Logging
Configured in `appsettings.json` with EF Core query logging enabled.

### External Services
- **ZIP Code Validation:** Zippopotam.us API with 3 retry attempts (exponential backoff)
- **Caching:** In-memory cache for ZIP validation results (24-hour expiration)

## Design Patterns

1. **Clean Architecture:** Domain → Application → Infrastructure → API
2. **CQRS:** Commands for writes, Queries for reads (via MediatR)
3. **Repository Pattern:** Abstraction over EF Core with Unit of Work
4. **Result Pattern:** Standardized operation results with success/error states
5. **Specification Pattern:** Encapsulated query logic in repositories
6. **Pipeline Behaviors:** Validation, Logging, and Performance monitoring via MediatR
7. **Delegating Handler Pattern:** HTTP correlation IDs and request/response logging for external services

---

# Requested Problem Resolution: Unstable SOAP API

### Scenario

**Problem Statement:**  
A shipping carrier has implemented a SOAP API for rate lookups that exhibits severe performance issues:
- **Response times exceed 12 seconds** on average
- **Blocks the user interface** during the request
- **Creates a poor user experience** with static loading screens
- **Cannot be replaced** (third-party vendor limitation)

**Question:**  
What architectural strategies and design patterns would you implement in both backend (.NET) and frontend (Angular) to:
- ✅ Avoid blocking the user interface
- ✅ Improve user experience
- ✅ Eliminate static loading screens
- ✅ Maintain system responsiveness

---

### Solution:

### Backend Strategy (.NET)

#### 1. Asynchronous Processing with Background Jobs
**Implementation:**
- Use **Azure Service Bus** to queue quote requests
- Return immediate response with a tracking ID to the client
- Process carrier API calls in background workers
- Store results in database for later retrieval

**Benefits:**
- User gets instant feedback
- API remains responsive
- Failed jobs can be retried automatically
- Scalable worker pools handle load

#### 2. Circuit Breaker Pattern with Polly
**Implementation:**
- Detect repeated failures and "open" the circuit
- Fast-fail subsequent requests during cooldown period
- Automatically attempt recovery after timeout
- Fallback to cached rates or alternative carriers

#### 3. Timeout
**Implementation:**
- Set aggressive timeouts (e.g., 5 seconds) with Polly

#### 4. Caching Strategy
**Implementation:**
- Cache successful carrier responses (distributed cache with Redis)
- Use **cache-aside** pattern for rate lookups
- Set appropriate TTL based on carrier rate change frequency

#### 5. Correlation and Logging
**Implementation:**
- **DelegatingHandler** for HTTP client pipeline
- Inject correlation IDs into all external requests
- Track request/response timing and failures
- Enable distributed tracing (Application Insights, OpenTelemetry)

### Frontend Strategy (Angular 21)

#### 1. Optimistic UI with Real-time Updates
**Implementation:**
- Use **signals** to manage quote request state
- Show immediate UI feedback with "processing" status
- Poll backend status endpoint or use **SignalR** for push notifications
- Update UI reactively when quote completes

#### 2. Progressive Disclosure with Skeleton Screens
**Implementation:**
- Replace static loading spinners with **skeleton screens**
- Show form structure while waiting for carrier data
- Use `computed` signals for derived loading states

#### 3. Timeout Indicators with User Control
**Implementation:**
- Show countdown timer for long-running operations
- Provide "Cancel" option that aborts HTTP request
- Graceful degradation with cached or fallback data

#### 4. HTTP Interceptor with Retry and Error Handling
**Implementation:**
- Automatic retry for transient failures (3 attempts with exponential backoff)
- Global error handling for timeout and 5xx errors
- User-friendly error messages

#### 5. Reactive State Management with Signals
**Implementation:**
- Centralized quote state using Angular **signals**
- No nested subscriptions (signal-based reactivity)
- Two-way binding with `model()` for form inputs

**Result:**  
A 12+ second blocking operation becomes a **sub-second user interaction** with background processing, real-time feedback, and graceful failure handling. Users remain productive while the system handles slow external APIs transparently.
