
# Student Directory API

## Project Overview

Student Directory API is a RESTful CRUD application
developed using ASP.NET Core Web API and C#.

It allows users to create, retrieve, update, and delete
student information.

## Technologies Used

- C#
- ASP.NET Core Web API
- REST API
- LINQ
- Swagger
- Postman

## Project Structure

StudentDirectoryAPI/
├── Controllers/
│   └── StudentsController.cs
├── Models/
│   └── Student.cs
├── Program.cs
├── appsettings.json
├── .gitignore
└── README.md

## Student Model

The Student model contains three properties:

- Id (int)
- Name (string)
- Department (string)

## API Endpoints

| HTTP Method | Endpoint | Description |
|-------------|----------|-------------|
| GET | /api/students | Get all students |
| GET | /api/students/{id} | Get student by ID |
| POST | /api/students | Add a new student |
| PUT | /api/students/{id} | Update student |
| DELETE | /api/students/{id} | Delete student |

## Sample JSON Input

{
  "id": 1,
  "name": "Arun",
  "department": "CSE"
}

## How to Run

1. Clone the repository.
2. Open the project in Visual Studio.
3. Restore NuGet packages.
4. Run the application.
5. Open Swagger UI in your browser.

## Data Storage

Student information is stored in a static
List<Student> in memory.

Note: Data is temporary and will be lost
when the application restarts.

## HTTP Status Codes

- 200 OK - Successful operation.
- 201 Created - Student created successfully.
- 400 Bad Request - Invalid request.
- 404 Not Found - Student not found.

## Future Improvements

- Integrate SQL Server.
- Implement Entity Framework Core.
- Add input validation.
- Add authentication and authorization.

## Author

Student Directory API Project
