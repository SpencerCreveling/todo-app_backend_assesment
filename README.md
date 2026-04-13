# TodoApp - Backend Assessment

A .NET Core backend API for a Todo application with caching, background jobs, and reporting.

## Tech Stack

- **.NET 8** - ASP.NET Core Web API
- **Entity Framework Core** - ORM with Code First approach
- **MySQL 8.0** - Primary database
- **Redis** - Caching layer
- **Quartz.NET** - Background job scheduling
- **AutoMapper** - Object-to-object mapping
- **Serilog** - Structured logging

## Project Structure

```
TodoApp_backend_assesment/
└── TodoApp.Server/
    └── src/
        ├── Todo.API/             # Web API controllers & configuration
        ├── Todo.Services/        # Business logic layer
        ├── Todo.Repositories/    # Data access layer
        ├── Todo.Models/          # Entity models
        ├── Todo.DTOs/            # Data transfer objects
        ├── Todo.Commons/         # Shared utilities
        └── MayNghien.Infrastructures/  # Infrastructure library
```

## Getting Started

### Prerequisites

- **.NET 8 SDK**
- **MySQL 8.0+**
- **Redis** (optional, for caching)
- **Docker** 20.10+ and **Docker Compose** 2.0+ (for containerized deployment)

### Local Development

1. **Navigate to server directory**
   ```bash
   cd TodoApp_backend_assesment/TodoApp.Server/src
   ```

2. **Configure database connection** in `appsettings.json`

3. **Run database migrations**
   ```bash
   cd Todo.API
   dotnet ef database update
   ```

4. **Run the API**
   ```bash
   dotnet restore
   dotnet run
   ```

   API: `https://localhost:7196`
   Swagger: `https://localhost:7196/swagger`

### Docker Deployment

1. **Create environment file**
   ```bash
   cp .env.example .env
   # Edit .env with your SMTP and Redis credentials
   ```

2. **Start all services**
   ```bash
   docker-compose up -d
   ```

   API: `http://localhost:8080`

## API Endpoints

### Todo Lists
- `GET /todo-lists/{id}` - Get todo list by ID
- `POST /todo-lists` - Create new todo list
- `PUT /todo-lists` - Update todo list
- `DELETE /todo-lists/{id}` - Delete todo list
- `POST /todo-lists/search` - Search todo lists

### Todo Items
- `GET /todo-items/{id}` - Get todo item by ID
- `POST /todo-items` - Create new todo item
- `PUT /todo-items` - Update todo item
- `DELETE /todo-items/{id}` - Delete todo item
- `POST /todo-items/search` - Search todo items

### Reports
- `GET /reports/progress` - Get progress report
- `POST /reports/snapshot` - Create daily snapshot
- `GET /reports/daily-completion-trend` - Daily completion statistics
- `GET /reports/priority-distribution` - Priority distribution data

### Jobs
- `POST /jobs/daily-report/trigger` - Trigger daily email report
- `POST /jobs/weekly-summary/trigger` - Trigger weekly summary
- `POST /jobs/task-reminder/trigger` - Trigger task reminder

## Configuration

### Email (for scheduled reports)
```bash
# .env
SMTP_USERNAME=your-email@gmail.com
SMTP_PASSWORD=your-gmail-app-password
RECIPIENT_EMAIL=recipient@example.com
```

### Background Jobs (Quartz.NET)
- Daily Task Report: 6:00 PM every day
- Weekly Summary: 9:00 AM every Monday
- Task Reminder: 8:00 AM every day

### Caching Strategy
- Search Results: 5-minute TTL
- Individual Records: 10-minute TTL
- Automatic invalidation on create/update/delete

## License

MIT License - see [LICENSE](LICENSE.txt)
