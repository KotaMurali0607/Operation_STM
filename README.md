# Smart Task Manager

A **Smart Task Manager** is a web-based application that helps users efficiently manage their daily tasks. The application allows users to create, update, track, and delete tasks while keeping everything organized in one place.

This project is built using **C#, ASP.NET Web API, Entity Framework, and SQL Server** to demonstrate backend API development and database integration.


## Features

* Create new tasks
* View all tasks
* Update existing tasks
* Delete tasks
* Mark tasks as completed
* Organized task management
* RESTful API structure


## Technologies Used

* **C#**
* **ASP.NET Web API**
* **Entity Framework**
* **SQL Server**
* **Visual Studio**
* **Git & GitHub**


## Project Structure

SmartTaskManager
│
├── Controllers
│   └── TaskController.cs
│
├── Models
│   └── TaskItem.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Migrations
│
└── Program.cs


## API Endpoints

| Method | Endpoint        | Description     |
| ------ | --------------- | --------------- |
| GET    | /api/tasks      | Get all tasks   |
| GET    | /api/tasks/{id} | Get task by ID  |
| POST   | /api/tasks      | Create new task |
| PUT    | /api/tasks/{id} | Update task     |
| DELETE | /api/tasks/{id} | Delete task     |


## Database

The project uses **SQL Server** as the database and **Entity Framework** as the ORM for managing database operations.

## How to Run the Project

1. Clone the repository

git clone https://github.com/yourusername/smart-task-manager.git

2. Open the project in **Visual Studio**

3. Configure the **SQL Server connection string** in `appsettings.json`

4. Run database migrations

update-database

5. Run the project

## Future Improvements

* Add user authentication
* Add task priority levels
* Add due date reminders
* Build a frontend (React / Angular)

## Author

KOTA MURALI
GitHub: https://github.com/KotaMurali0607

---

⭐ If you like this project, feel free to give it a star!
