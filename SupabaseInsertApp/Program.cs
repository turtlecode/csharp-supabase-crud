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

        string sql = "INSERT INTO users (name, email) VALUES (@name, @email)";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("name", "Turtle Code");
        command.Parameters.AddWithValue("email", "turtle@example.com");

        int rowsAffected = command.ExecuteNonQuery();

        Console.WriteLine($"{rowsAffected} row inserted successfully.");
    }
}
