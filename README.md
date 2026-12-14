# Week4_CRUD
# Campus Student Records

## Project Description

Campus Student Records is a Windows Forms application
designed to manage student information. It allows users
to add, view, update, and delete student records using
a SQL Server LocalDB database.

The project applies the GUI design principles from
Week 3 and the database operations developed in Week 4
for the Week 5 midterm milestone.

## Features

- Add, view, update, and delete student records.
- Automatic student counter.
- Required field and input length validation.
- Year level validation from 1 to 4.
- Parameterized SQL queries.
- Record selection and deletion confirmation.
- Friendly database error messages.

## Technologies Used

- C#
- Windows Forms (.NET)
- Visual Studio
- SQL Server LocalDB
- Microsoft.Data.SqlClient
- Git and GitHub

## Prerequisites

- Windows operating system
- Visual Studio with .NET Desktop Development workload
- Compatible .NET SDK
- SQL Server LocalDB
- Microsoft.Data.SqlClient NuGet package

## Database Setup

1. Open the project in Visual Studio.
2. Open SQL Server Object Explorer.
3. Connect to (localdb)\MSSQLLocalDB.
4. Open the setup.sql file.
5. Execute the script on a fresh LocalDB instance
   where FloresCampusDB does not yet exist.
6. Confirm that FloresCampusDB and dbo.Students exist.
7. Verify that the sample records are displayed.

Do not execute the setup script again if the
database has already been created.

## Running the Application

1. Clone or download this repository.
2. Open the Week4_CRUD solution or project.
3. Restore the required NuGet packages.
4. Complete the database setup.
5. Build the project.
6. Press F5 to run the application.

## Class Structure

| Class | Responsibility |
|---|---|
| Form1 | Handles the interface, events, and validation. |
| Student | Represents student information. |
| StudentRepository | Handles database CRUD operations. |
| DatabaseConnection | Manages the database connection. |
| Program | Serves as the application entry point. |

## Input Validation

- Full Name is required and limited to 100 characters.
- Course is required and limited to 20 characters.
- Year Level must be a whole number between 1 and 4.
- A student must be selected before updating or deleting.

## Testing

The test plan covers CRUD operations, valid and invalid
boundaries, apostrophe input, blank fields, nonnumeric
input, input length, and database connection failure.

## Data Privacy

The application uses fictional student records for
academic testing. No real student records or passwords
should be included in the repository.

## Academic Information

Course: ITELEC2 - C# Language

Activity: Week 5 - Milestone 1 Midterm Preparation
and Defense

National Teachers College

