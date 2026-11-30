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
                    INSERT INTO Students (Name, Age, Address)
                    VALUES (@Name, @Age, @Address)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", "Ram");
                    cmd.Parameters.AddWithValue("@Age", 20);
                    cmd.Parameters.AddWithValue("@Address", "Pokhara");

                    int result = cmd.ExecuteNonQuery();

                    Console.WriteLine(result + " record inserted successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}