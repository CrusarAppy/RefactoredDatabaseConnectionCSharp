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

                string query = "SELECT * FROM Students";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine("ID: " + reader["Id"]);
                        Console.WriteLine("Name: " + reader["Name"]);
                        Console.WriteLine("Age: " + reader["Age"]);
                        Console.WriteLine("Address: " + reader["Address"]);

                        Console.WriteLine("-----------------------");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}