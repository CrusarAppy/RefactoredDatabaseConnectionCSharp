using System;
using Microsoft.Data.SqlClient;

// dotnet add package Microsoft.Data.SqlClient
class Program
{
    static void Main()
    {
        string connectionString =
            @"Server=localhost;Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

        SqlConnection con = new SqlConnection(connectionString);

        try
        {
            con.Open();

            Console.WriteLine("Database connected successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Connection Error: " + ex.Message);
        }
        finally
        {
            con.Close();
        }
    }
}