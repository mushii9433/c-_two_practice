using System;
using System.Data;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        SqlConnection con = new SqlConnection(
        @"Data Source=.;Initial Catalog=SchoolDB;Integrated Security=True;TrustServerCertificate=True");

        SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Students", con);

        SqlCommandBuilder cb = new SqlCommandBuilder(da);

        DataTable dt = new DataTable();

        da.Fill(dt);

        // Add new student
        DataRow row = dt.NewRow();
        row["ID"] = 3;
        row["Name"] = "Mohamed";
        dt.Rows.Add(row);

        // Save changes
        da.Update(dt);

        Console.WriteLine("Student Added Successfully!");

        con.Close();
    }
}