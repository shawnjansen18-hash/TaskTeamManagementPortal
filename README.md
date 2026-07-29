# Task Team Management Portal

A Blazor Web App for managing team tasks. Registered users can create tasks, assign them to others, view assigned work, update task status, and track progress through a dashboard.

## Technologies Used

- .NET 10
- Blazor
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server / Azure SQL
- Radzen Blazor Components
- Git and GitHub

## Features 
- User Registration, login, and logout
- Authenticated access to task pages
- Create, edit, delete, and view task details
- Assign tasks to registered users
- My tasks grid with paging, sorting, filtering, and searching
- Dashboard summary counts
- Mark tasks as completed
- Radzen notifications for task actions 

## Setup Instructions
1. Clone the repository 
2. Open the solution in Visual Studio.
3. Confirm the connection string in `appsettings.json`	
4. Open Package Manager Console
5. Run: 
	```powershell
	Update-Database
6. Run the application
7. Register a user account and start creating tasks

## Database Setup 
- Since the project uses Entity Framework Core Code First migrations, to create or update the database run:
																											```powershell
																											Update-Database
## Azure SQL Connection Instructions

