# BookStore

A small online book store built with ASP.NET Web Forms (C#, .NET Framework 4.8) and SQL Server LocalDB, developed solo over three one-week Scrum sprints.

## Features
- Sign up with field validation and salted password hashing
- Login and logout with Customer and Admin roles
- Browse and search books
- Admin: add, edit and delete books (with a delete confirmation)
- Shared master page for a consistent layout

## Run it
1. Open `BookStore.slnx` in a recent version of Visual Studio (2022 17.13 or newer, or 2026).
2. Add an empty database: right-click `App_Data` > Add > New Item > SQL Server Database, named `BookStore.mdf`.
3. Run `database/01_create_tables_and_seed.sql` against it.
4. Press Ctrl+F5, sign up, then run `database/02_make_admin.sql` (edit the username if needed) to make that account an Admin.

## Documentation
- `docs/1-SRS`: requirements specification and compliance check
- `docs/2-Wireframes`: wireframe comparisons
- `docs/3-Sprint-Planning`: sprint backlogs and reviews
- `docs/4-Test-Cases`: test case document
- `docs/screenshots`: screenshots of the application
