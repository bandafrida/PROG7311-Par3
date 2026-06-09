# PROG7311 – Part 3: Containerized Global Logistics Management System (GLMS)

## Student Information

**Student Name:** Frida Banda
**Student Number:** ST10233318
**Module:** PROG7311
**Assessment:** Part 3 – Docker Containerization and Deployment
**Project:** Global Logistics Management System (GLMS)

---

# Project Overview

The Global Logistics Management System (GLMS) is an enterprise web application developed using ASP.NET Core Web API, Entity Framework Core, SQL Server, Docker, and Docker Compose. The system was designed to assist logistics organizations in managing clients, contracts, and service requests through a scalable and containerized architecture.

Part 3 focuses on containerizing the application using Docker and Docker Compose, enabling the solution to run consistently across different environments while demonstrating modern cloud-native deployment practices.

---

# Technologies Used

* ASP.NET Core Web API (.NET 10)
* Entity Framework Core
* SQL Server 2022
* Docker
* Docker Compose
* Swagger/OpenAPI
* xUnit Testing Framework
* GitHub
* Visual Studio 2026

---

# System Features

The application provides functionality for:

### Client Management

* Create Clients
* View Clients
* Update Client Information
* Delete Clients

### Contract Management

* Create Contracts
* View Contracts
* Update Contracts
* Delete Contracts

### Service Request Management

* Create Service Requests
* Track Service Requests
* Manage Service Request Status

### Currency Conversion Service

* Integration with external API
* Supports currency conversion calculations

---

# Docker Architecture

The solution is containerized using Docker Compose and consists of three containers:

## 1. SQL Server Container

Container Name:

```text
sql-server-db
```

Responsibilities:

* Stores all application data
* Hosts the GLMS database
* Provides persistent storage

Port Mapping:

```text
1433:1433
```

---

## 2. Backend API Container

Container Name:

```text
glms-backend-api
```

Responsibilities:

* Hosts the ASP.NET Core Web API
* Processes business logic
* Provides RESTful API endpoints
* Communicates with SQL Server

Port Mapping:

```text
7237:8080
```

---

## 3. Frontend Container

Container Name:

```text
glms-frontend-web
```

Responsibilities:

* Hosts the front-end application
* Communicates with the backend API

Port Mapping:

```text
7295:8080
```

---

# Running the Application

## Prerequisites

Install:

* Docker Desktop
* .NET SDK
* Visual Studio 2026

---

## Clone Repository

```bash
git clone https://github.com/bandafrida/PROG7311-Par3.git
```

Navigate to the project:

```bash
cd PROG7311-Par3
```

---

## Start Containers

Run:

```bash
docker compose up --build
```

Docker will automatically:

* Build the API image
* Create SQL Server container
* Create Backend API container
* Create Frontend container
* Establish container networking

---

## Verify Running Containers

Run:

```bash
docker ps
```

Expected Output:

```text
sql-server-db
glms-backend-api
glms-frontend-web
```

---

# Database Configuration

The application uses SQL Server running inside a Docker container.

Connection String:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=sql-server-db,1433;Database=GLMSDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True;"
  }
}
```

---

# Entity Framework Core

The project uses Entity Framework Core Code-First Migrations.

Migrations included:

* InitialCreate
* AddClients
* LinkClientAndContract

Database updates are automatically applied during application startup using:

```csharp
db.Database.Migrate();
```

---

# API Documentation

Swagger is enabled for API testing and documentation.

Access Swagger:

```text
http://localhost:7237/swagger
```

Available API Endpoints:

### Clients API

```text
GET /api/clients
POST /api/clients
GET /api/clients/{id}
PUT /api/clients/{id}
DELETE /api/clients/{id}
```

### Contracts API

```text
GET /api/contracts
POST /api/contracts
GET /api/contracts/{id}
PUT /api/contracts/{id}
DELETE /api/contracts/{id}
```

### Service Requests API

```text
GET /api/servicerequests
POST /api/servicerequests
GET /api/servicerequests/{id}
PUT /api/servicerequests/{id}
DELETE /api/servicerequests/{id}
```

---

# Unit Testing

The solution includes automated tests using xUnit.

Test Project:

```text
TechMove.GLMS.Tests
```

Tests verify:

* API functionality
* Business logic
* Contract operations
* Service request validation

Run tests using:

```bash
dotnet test
```

---

# GitHub Repository

Project Repository:

```text
https://github.com/bandafrida/PROG7311-Par3
```

---

# Evidence Included

The submission includes:

* Docker Compose configuration
* Dockerfile
* SQL Server Container
* Backend API Container
* Frontend Container
* Swagger API testing
* Entity Framework migrations
* Unit testing evidence
* GitHub repository link
* Technical report
* Demonstration video

---

# Conclusion

This project successfully demonstrates the implementation of a containerized enterprise application using ASP.NET Core, SQL Server, Docker, and Docker Compose. The GLMS solution provides a scalable and portable architecture that supports client, contract, and service request management while following modern software development and deployment practices. The use of containerization ensures consistent execution across development and deployment environments, making the system reliable, maintainable, and suitable for enterprise-scale logistics operations.

---

**Author:** Frida Banda
**Student Number:** ST10233318
**Module:** PROG7311
**Project:** Global Logistics Management System (GLMS) – Part 3 Containerized Deployment
