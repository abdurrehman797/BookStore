# BookStore: Online Book Store

A web-based online book store built with **ASP.NET Web Forms** (C#, .NET Framework 4.8) and **SQL Server LocalDB**. Visitors can browse and search a catalogue of books, users can register and log in, and an administrator can add, edit and delete books.

Developed by one student, following Scrum over three one-week sprints, for **CS-326 Software Engineering**, NED University of Engineering and Technology (Instructor: Sir Ali Akhtar).

## Features

- User registration (Signup) with field validation
- Login and logout with role-based access (Customer and Admin)
- Browse the list of all books (ID, Title, Author, Price)
- Search books by title or author
- Admin only: add, edit, and delete books (delete requires confirmation)
- Consistent header, menu and footer on every page through a master page

Online payment, shopping cart and third-party services are outside the scope of Version 1.0.

## Pages

| Page | Purpose | Main elements |
|------|---------|---------------|
| Home | Welcome page | Heading, short introduction, Browse Books button |
| Login | Authenticate a user | Username, Password, Login button, Sign up link |
| Signup | Register a new user | Full Name, Email, Username, Password, Confirm Password, Register button |
| Books | View and manage books | Search box, Add Book button, table with Edit and Delete actions |
| Add/Edit Book | Admin only | Title, Author, Price, Save and Cancel buttons |

## User Roles

| Role | Can do |
|------|--------|
| Visitor | View Home and Books, search books, go to Login and Signup |
| Customer | Everything a Visitor can do, plus logout from a personal session |
| Admin | Everything a Customer can do, plus add, edit and delete books |

## Technology Stack

- **Framework:** ASP.NET Web Forms, C#, .NET Framework 4.8
- **Database:** SQL Server LocalDB, accessed through ADO.NET (`System.Data.SqlClient`) with parameterized queries only
- **Hosting:** IIS Express (development) or IIS (deployed)
- **IDE:** Visual Studio Community on Windows
- **Wireframes:** Balsamiq

## Getting Started

### Requirements

- Windows 10 or later (64-bit), 4 GB RAM (8 GB recommended)
- Visual Studio Community with the **ASP.NET and web development** workload
- .NET Framework 4.8
- SQL Server LocalDB (included with the Visual Studio workload)
- A current version of Chrome, Edge or Firefox with JavaScript enabled, screen width of at least 1024 px

### Run locally

1. Clone the repository:
   ```
   git clone <repository-url>
   ```
2. Open `BookStore.sln` in Visual Studio.
3. Set up the database by running the SQL script in the `database/` folder against LocalDB. This creates the `Users` and `Books` tables.
4. Check the connection string in `Web.config` points to your LocalDB instance.
5. Press **F5** (or **Ctrl + F5**) to run the site on IIS Express.

An Admin account must exist in the database before first use.

## Repository Structure

```
BookStore/
├── BookStore.sln
├── BookStore/              Web project (Site.Master, pages, code-behind)
├── database/               SQL scripts for the Users and Books tables
├── docs/
│   ├── 1-SRS/              Software Requirements Specification
│   ├── 2-Wireframes/       Balsamiq wireframes (Home, Login, Signup, Books)
│   ├── 3-Sprint-Planning/  Sprint backlogs and planning documents
│   ├── 4-Test-Cases/       Test Case Document
│   └── 5-User-Guide/       User and admin guides
├── README.md
└── .gitignore
```

## Database

Two tables, each with an auto-numbered primary key:

- **Users:** `UserId`, `FullName`, `Email`, `Username` (unique, 4 to 20 letters or digits), `PasswordHash`, `Role` (Customer or Admin, default Customer)
- **Books:** `BookId`, `Title`, `Author`, `Price` (greater than 0)

## Security

- Passwords are hashed with a salt before storage and are never stored as plain text
- All database access uses parameterized queries to prevent SQL injection
- Add, edit and delete actions are restricted to the Admin role; other users are redirected to Login
- All inputs are validated on the server as well as in the browser
- Sessions expire after 20 minutes of inactivity

## Developer

**Abdur Rehman (CS-24098)** works on this project individually and covers all Scrum roles: Developer, Scrum Master, Product Owner and Tester.

## Sprint Plan

| Sprint | Goal | Deliverables |
|--------|------|--------------|
| Sprint 1 (Week 1) | Foundation and user access | SRS; wireframes (Home, Login, Signup, Books); master page (`Site.Master`) and Home page; Login and Signup pages with field validation; basic ASP.NET controls; Sprint 1 backlog and planning document |
| Sprint 2 (Week 2) | Data and catalogue management | Database tables (Users, Books); controls linked to the database; Books page with Select; Add, Update and Delete operations; Logout; Search; Sprint 2 backlog |
| Sprint 3 (Week 3, final) | Testing and release | Check of all functions against the SRS; Test Case Document with varied inputs; bug fixes; sprint review and backlog document; final documentation and demo |

## Documentation

- [Software Requirements Specification](docs/1-SRS/BookStore_SRS.pdf)

## Commit Convention

Commit messages use a short prefix followed by a description, for example:

```
feat: add Site.Master with header, menu and footer (FR-10)
fix: correct password length validator
docs: add Sprint 1 backlog
```

Each sprint is marked with a Git tag: `sprint-1`, `sprint-2`, `sprint-3`.

## Acknowledgments

Prepared for CS-326 Software Engineering under the guidance of Sir Ali Akhtar.
