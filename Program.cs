using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string cs = @"Data Source=.\SQLEXPRESS01;
        Initial Catalog=StudentDB;
        Integrated Security=True;
        TrustServerCertificate=True";

        SqlConnection con = new SqlConnection(cs);

        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Students", con);

        SqlCommandBuilder cb = new SqlCommandBuilder(da);

        DataTable dt = new DataTable();
        da.Fill(dt);

        DataRow row = dt.NewRow();
        row["StudentID"] = 4;
        row["StudentName"] = "Fatima";
        row["Department"] = "IT";
        row["Age"] = 20;

        dt.Rows.Add(row);

        da.Update(dt);

        Console.WriteLine("Student Added Successfully!");

        Console.ReadKey();
    }
}