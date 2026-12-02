# University Management System

A console-based university management app written in **C# / .NET 8**. It lets an administrator log in and manage **students**, **courses** and **enrollments with grades**, and is organized into models, services and screens.

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat&logo=dotnet&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![Console](https://img.shields.io/badge/UI-Console-333333?style=flat)

## Features

- **Login screen:** simple username/password check before you reach the main menu
- **Student management:** add, find, update (name, age, ID) and remove students
- **Course management:** add, find, update (name, credit hours, ID) and remove courses
- **Enrollments (service layer):** enroll students in courses, record and update grades, list enrollments per student or per course
- Menu navigation validates choices and re-prompts on invalid input

## Architecture

```
screens/    Console UI: menus, input handling, output
   │
Services/   Business logic: ManageSutdent, ManageCourse, ManageEnrollment, ManageUsers
   │
models/     Domain classes: student, course, Enrollment, user
```

Data is currently kept **in memory** (generic `List<T>` collections inside each service). The service layer is isolated from the UI, so a database (for example SQL Server through ADO.NET or EF Core) can be added later without changing the screens.

## Getting Started

**Requirements:** [.NET 8 SDK](https://dotnet.microsoft.com/download) or later.

```bash
git clone https://github.com/ashrafibrahimelsawy/university-management-system.git
cd university-management-system
dotnet run --project ConsoleApp2
```

A demo account is created at startup: username **`a`**, password **`a`**.

## What I Practiced

- Object-oriented design: classes, encapsulation, constructors, `ToString()` overrides
- Separating UI, business logic and models into their own layers
- Working with collections and relationships between objects (student ↔ course through enrollment)
- Building a menu-driven console UI

## Roadmap

- [ ] Console screens for enrollments and grades
- [ ] Validate numeric input on data-entry screens
- [ ] Persist data in SQL Server
- [ ] Hash stored passwords
- [ ] GPA calculation per student

## Author

**Ashraf Elsawy**: [LinkedIn](https://www.linkedin.com/in/ashraf--ibrahim) · [GitHub](https://github.com/ashrafibrahimelsawy)
