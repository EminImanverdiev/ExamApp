# Task Management App


## Features
- View all tasks
- Create a new task
- Edit an existing task
- View task details
- Sort tasks by Priority and Deadline
- Runtime-calculated Status (not stored in database)

## Technologies
- ASP.NET Core MVC
- Entity Framework Core
- PostgreSQL
- Repository Pattern
- Service Layer
- Dependency Injection
- Partial View

## Task Status Logic
Status is calculated during runtime:
- `Done` if `IsCompleted = true`
- `Overdue` if deadline has passed
- `Urgent` if deadline is within next 24 hours
- `Active` otherwise

## Validation
Manual validation is implemented in Service layer:
- Title cannot be empty
- Deadline cannot be in the past

## How to Run
1. Update PostgreSQL connection string in `appsettings.json`
