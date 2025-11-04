 Employee Project Tracker (ASP.NET Core MVC)

 Features

1. Employee Management
- Add, edit, view, and delete employees.
- Search by name or department.
- Displays number of projects assigned to each employee.
- On employee delete → Related assignments are also removed.

2. Project Management
- Add, edit, view, and delete projects.
- Assigned Date required
- Displays employee  assigned to each project.

3. Assignment Management
- Assign employees to projects with:
  - Role
  - Allocated Hours
  - Assigned Date
- Prevents duplicate (Employee + Project) assignment.
- Displays assignments with related employee & project names.
- Includes Details View showing full assignment info.

4. Dashboard (Bonus Enhancement)
- Displays quick navigation menu.
- Modern glass UI design using Bootstrap + soft pastel theme.

---

 Tech Stack

| Component | Technology |
|---------|------------|
| Framework | ASP.NET Core 6 MVC |
| Language | C# |
| Database | SQL Server (LocalDB) |
| ORM | Entity Framework Core (Code First) |
| UI | HTML, CSS, Bootstrap |

---








📂 Project Structure
EmployeeProjectManagement

 Controllers
   ├── AssignmentController .cs
   ├── EmployeeController .cs
   ├── ProjectController  .cs
   └── HomeController .cs


 Models
   
   ├── AppDbContex .cs
   ├── Assignment .cs
   ├── Employee .cs
   └── Project .cs

 Views
   └── Employee
              ├── Create .cshtml
              ├── Delete .cshtml
              ├── Edit .cs
              └── Index .cs           
   └──  Project
              ├── Create .cshtml
              ├── Delete .cshtml
              ├── Edit .cs
              └── Index .cs           
└── Assignment
              ├── Create .cshtml
              ├── Delete .cshtml
              ├── Edit .cs
              └── Index .cs                    
   └── Shared/
             └──Layout .cshtml
   └── Home
               └──Index .cshtml


 Database Setup

1.Open Package Manager Console
Tools → NuGet Package Manager → Package Manager Console

2.Run Migrations
Add-Migration InitialCreate
Update-Database

This will create database tables automatically.

---

 ▶️How to Run

1. Open the solution in Visual Studio 2022
2. Ensure database connection string is correct in `appsettings.json`
3. Press F5 or click Run

The application will launch in the browser.

---

Notes

- Deleting an Employee or Project automatically removes related assignments.
- Validation rules ensure data integrity.
- UI is clean, responsive, and user-friendly.

---

Suguna M


