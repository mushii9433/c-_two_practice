using System;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        // Change the server name if your SQL Server instance is different.
        string connectionString =
            @"Server=.\SQLEXPRESS01;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

        using SqlConnection connection = new SqlConnection(connectionString);

        string query = "SELECT StudentID, StudentName, Department, Age FROM Students";

        using SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
        using SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

        DataTable students = new DataTable();
        adapter.Fill(students);

        // INSERT: add a new student.
        DataRow newStudent = students.NewRow();
        newStudent["StudentID"] = 4;
        newStudent["StudentName"] = "Fatima";
        newStudent["Department"] = "IT";
        newStudent["Age"] = 20;
        students.Rows.Add(newStudent);

        // UPDATE: change Ahmed's age.
        students.Rows[0]["Age"] = 24;

        // DELETE: remove Amina (the second original row).
        students.Rows[1].Delete();

        // Save all changes to SQL Server.
        adapter.Update(students);

        Console.WriteLine("Changes saved successfully!");
        Console.WriteLine("\nStudents currently in the database:");

        // Read the latest records again for display.
        students.Clear();
        adapter.Fill(students);

        foreach (DataRow student in students.Rows)
        {
            Console.WriteLine(
                $"{student["StudentID"]} - {student["StudentName"]} - " +
                $"{student["Department"]} - {student["Age"]}");
        }

        Console.ReadKey();
    }
}
