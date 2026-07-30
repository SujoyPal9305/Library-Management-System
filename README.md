# LMSystem — Library Management System

A full-stack Library Management System built with **ASP.NET Core MVC**,
**Entity Framework Core**, and **SQL Server LocalDB**.

## Features
- CRUD modules: Books, Borrow/Return, Students, Librarians, Magazines, Newspapers
- Borrow/return workflow with live availability (Book–BorrowRecord relationship)
- Authentication: sign up, login, and password reset (session-based, PBKDF2-hashed)
- Dashboard with live counts and featured books
- Search and pagination across catalogue modules
- Responsive themed UI (Bootstrap 5 + custom CSS), book covers, loading screens
- About / Contact / Home pages
- xUnit test project (FluentAssertions, EF Core InMemory)

## Tech Stack
ASP.NET Core MVC (.NET 9) · C# · Entity Framework Core · SQL Server LocalDB ·
Bootstrap 5 · JavaScript · jQuery unobtrusive validation

## Run
    dotnet ef database update --project LMSystem
    dotnet run --project LMSystem

Login: admin / 12345
