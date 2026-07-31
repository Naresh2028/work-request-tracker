# Work Request Tracker

A simple Work Request Tracker built with ASP.NET Core Web API, React, Entity Framework Core, and SQL Server using Clean Architecture.

---

## Technology Stack

### Backend
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server

### Frontend
- React
- Axios

---

## Project Architecture

The solution follows Clean Architecture.

```
Presentation (API)
        │
        ▼
Application (Services, DTOs)
        │
        ▼
Infrastructure (Repositories, EF Core)
        │
        ▼
SQL Server
```

### Project Structure

```
Work_Request_Tracker.API
Work_Request_Tracker.Application
Work_Request_Tracker.Domain
Work_Request_Tracker.Infrastructure
```

---

## Database Relationship

```
Client (1)
   │
   └───────────────< WorkRequest (Many)
                           │
                           └──────────────< Note (Many)
```

- One Client can have many Work Requests.
- One Work Request can have many Notes.

---

## API Endpoints

| Method | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/workrequest` | Get all work requests |
| GET | `/api/workrequest/{id}` | Get work request by id |
| POST | `/api/workrequest` | Create work request |
| PATCH | `/api/workrequest/{id}/status` | Update status |
| POST | `/api/workrequest/{id}/notes` | Add note |

---

## How to Run

1. Clone the repository.

```bash
git clone <repository-url>
```

2. Update the connection string in

```
Work_Request_Tracker.API/appsettings.json
```

(Connection string is provided in the submission email.)

3. Apply migrations

```bash
dotnet ef database update --project Work_Request_Tracker_Infrastructure --startup-project Work_Request_Tracker.API
```

4. Run the API.

5. Open Swagger.

```
https://localhost:<port>/swagger
```

---

## Features

- Create Work Requests
- View Work Requests
- Update Work Request Status
- Add Notes
- Client Management
- Global Exception Middleware
- EF Core Code First

---

## Author

Naresh Nagaraj
