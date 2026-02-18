using System;
using Microsoft.Extensions.Configuration;
using Npgsql;

class Program
{
    static void Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection");

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        Console.Write("Enter user id to delete: ");
        int userId = int.Parse(Console.ReadLine());

        string sql = "DELETE FROM users WHERE id = @id";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", userId);

        int rowsAffected = command.ExecuteNonQuery();

        if (rowsAffected > 0)
            Console.WriteLine("User deleted successfully.");
        else
            Console.WriteLine("User not found.");
    }
}
