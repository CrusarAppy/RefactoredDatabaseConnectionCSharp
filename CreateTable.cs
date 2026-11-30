using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString =
            @"Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;";

        using (SqlConnection con = new SqlConnection(connectionString))
        {
            try
            {
                con.Open();

                string query = @"
                    CREATE TABLE Students
                    (
                        Id INT PRIMARY KEY IDENTITY(1,1),
                        Name VARCHAR(100),
                        Age INT,
                        Address VARCHAR(100)
                    )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine("Table created successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}