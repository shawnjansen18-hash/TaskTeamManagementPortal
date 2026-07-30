# Task Team Management Portal

A Blazor Web App for managing team tasks. Registered users can create tasks, assign them to others, view assigned work, update task status, and track progress through a dashboard.

## Technologies Used

- .NET 10
- Blazor Web App
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server / Azure SQL
- Radzen Blazor Components
- Git and GitHub

## Features

- User registration, login, and logout
- Authenticated access to task pages
- Create, edit, delete, and view task details
- Assign tasks to registered users
- My Tasks page for tasks assigned to the current user
- All Tasks grid with paging, sorting, filtering, and searching
- Dashboard summary counts
- Mark tasks as completed
- Radzen notifications for task actions

## Setup Instructions

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Confirm the connection string in `appsettings.json`.
4. Open Package Manager Console.
5. Run:

```powershell
Update-Database
```

6. Run the application.
7. Register a user account and start creating tasks.

## Database Setup

The project uses Entity Framework Core Code First migrations.

To create or update the database, run:

```powershell
Update-Database
```

Or using the .NET CLI:

```powershell
dotnet ef database update
```

## Azure SQL Connection Instructions

Create an Azure SQL Database and update the `DefaultConnection` connection string in configuration.

Do not commit real passwords or secrets to GitHub. For production or shared environments, store the connection string using user secrets, environment variables, or Azure App Service configuration.

Example connection string format:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:<server-name>.database.windows.net,1433;Initial Catalog=<database-name>;Persist Security Info=False;User ID=<username>;Password=<password>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

After updating the connection string, run:

```powershell
Update-Database
```

## Screenshots

### Dashboard

![Dashboard](Screenshots/dashboard.png)

### Create Task

![Create Task](Screenshots/create-task.png)

### My Tasks

![My Tasks](Screenshots/my-tasks.png)

### Task Details

![Task Details](Screenshots/task-details.png)

### Edit Task

![Edit Task](Screenshots/edit-task.png)

## Assumptions

- Only authenticated users can access task management pages.
- Any registered user can assign a task to any other registered user.
- Task priority and status are stored as enums.
- Outstanding tasks are tasks that are not completed.
