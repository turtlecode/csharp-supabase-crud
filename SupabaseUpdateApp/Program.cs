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

        Console.Write("Enter user id to update: ");
        int userId = int.Parse(Console.ReadLine());

        Console.Write("Enter new name: ");
        string newName = Console.ReadLine();

        Console.Write("Enter new email: ");
        string newEmail = Console.ReadLine();

        string sql = "UPDATE users SET name = @name, email = @email WHERE id = @id";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", userId);
        command.Parameters.AddWithValue("name", newName);
        command.Parameters.AddWithValue("email", newEmail);

        int rowsAffected = command.ExecuteNonQuery();

        if (rowsAffected > 0)
            Console.WriteLine("User updated successfully.");
        else
            Console.WriteLine("User not found.");
    }
}
