# SQL CommandBuilder Object

## Introduction
SQL CommandBuilder is a class in ADO.NET. It works with `SqlDataAdapter` and automatically creates the INSERT, UPDATE, and DELETE commands needed to save changes to a database.

## Objective
The purpose of this project is to demonstrate how `SqlCommandBuilder` can add, update, and delete student records in SQL Server.

## Tools Used
- C#
- .NET 8
- SQL Server
- ADO.NET
- Microsoft.Data.SqlClient

## How It Works
1. `SqlConnection` connects the C# program to SQL Server.
2. `SqlDataAdapter` runs a SELECT query and retrieves student records.
3. `SqlCommandBuilder` creates the INSERT, UPDATE, and DELETE commands.
4. `DataTable` holds the records in memory.
5. Changes are made to the `DataTable`.
6. `SqlDataAdapter.Update()` sends those changes to SQL Server.

## Example
The program:
- Adds a student named Fatima.
- Changes Ahmed's age.
- Deletes Amina.
- Saves the changes to SQL Server.

## How to Run
1. Open `Database/StudentDB.sql` in SQL Server Management Studio (SSMS).
2. Execute the script to create the database and sample records.
3. Open `SQLCommandBuilderExample.csproj` in Visual Studio.
4. In `Program.cs`, update the server name in the connection string if your SQL Server instance is different.
5. Run the project.

## Screenshots
Add your own screenshots to the `Screenshots` folder:
- Database.png – StudentDB and Students table in SSMS.
- Code.png – Program.cs in Visual Studio.
- Output.png – successful program output.
- TableAfterUpdate.png – Students table after running the program.

## Conclusion
SQL CommandBuilder makes simple database updates easier because it automatically generates INSERT, UPDATE, and DELETE commands from a suitable SELECT query.
