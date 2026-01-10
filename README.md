# Employee_Management_System
It includes a **.NET 8 REST API** (Create + Get endpoints) and a **React UI**.The system allows users to create employees and view employee records, with data stored in Azure Cosmos DB.

## Tech Stack

- **Backend:** ASP.NET Core Web API (.NET 8)
- **Frontend:** React (Vite)
- **Database:** Azure Cosmos DB for NoSQL
- **Cloud:** Azure App Service + GitHub Actions 

## Architecture (4-tier)

This solution follows a clean **4-tier structure**:

- **EmployeeManagement.API**
  - Controllers (HTTP endpoints), Swagger, CORS, Dependency Injection wiring
- **EmployeeManagement.Application**
  - DTOs, Interfaces, Use-cases/Services (business flow)
- **EmployeeManagement.Domain**
  - Entities and core domain model (Employee)
- **EmployeeManagement.Infrastructure**
  - Cosmos DB repository implementation + Cosmos DB initializer


## Async Operation


An async operation is used in the React UI:

   - Function: loadEmployees() in ui/src/App.jsx
   
   - It uses await getEmployees() to fetch employees asynchronously from the API.
   
Purpose:
   - Prevent UI blocking while data loads
   
   - Show loading + error states
   
   - Refresh list after creating a new employee

## Data Layer – Cosmos DB 

- Azure Cosmos DB
  
- Partition Key: /department
  
- Auto-created database and container at startup

## Deployment

- Backend Deployment (Azure App Service)
  
  * Deployed from Backend branch
  
  * Uses Azure App Service
  
Base URL (Production) - https://emp-api-h8etdybcgjfaa9ab.centralindia-01.azurewebsites.net/swagger/index.html

- Frontend Deployment (Azure Static Web Apps)
  
   * Deployed from Frontend branch
  
Frontend URL - https://black-tree-04a390d00.1.azurestaticapps.net

## CI/CD with GitHub Actions

- Automatic build & deploy on push
  
- Separate workflows for:
  
     * Backend (App Service)
  
     * Frontend (Static Web Apps)

## Optional

-Mediator Pattern (MediatR) — Benefits 

* This project does not use MediatR, but it would be beneficial in a larger system because:

* Reduces coupling: Controllers depend only on IMediator instead of directly calling services.

* Cleaner controllers: API layer stays thin (Send(command/query)), business logic moves into handlers.

* Supports CQRS naturally: Separate Commands (write) and Queries (read) which improves readability.

* Cross-cutting concerns become easy: Validation, logging, authorization, caching can be added centrally

## UI
<img width="1356" height="586" alt="image" src="https://github.com/user-attachments/assets/b422848e-7f4a-47e6-b8cd-7168d98330b0" />

