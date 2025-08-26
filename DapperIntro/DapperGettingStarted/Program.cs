using Dapper;
using DapperGettingStarted.Models;
using Microsoft.Data.SqlClient;

string connectionString = "Server=localhost;Database=DapperDemo;User=sa;Password=<YourPasswrd>;TrustServerCertificate=True;";

using (var connection = new SqlConnection(connectionString))
{
    connection.Open();
    //string sql = "SELECT Id, FirstName, LastName FROM Users";
    //var users = (await connection.QueryAsync<User>(sql)).ToList();

    await ListUsersInDb(connection);

    // INSERT
    var newUser = new User { FirstName = "New", LastName = "User" };
    string insertSql = "INSERT INTO Users (FirstName, LastName) VALUES (@FirstName, @LastName)";
    var affectedRows = await connection.ExecuteAsync(insertSql, newUser);
    Console.WriteLine($"Inserted {affectedRows} new user(s).");
    await ListUsersInDb(connection);

    // UPDATE
    var userToUpdate = new User { LastName = "User", FirstName = "Updated" };
    string updateSql = "UPDATE Users SET FirstName = @FirstName WHERE LastName = @LastName";
    affectedRows = await connection.ExecuteAsync(updateSql, userToUpdate);
    Console.WriteLine($"Updated {affectedRows} user(s).");
    await ListUsersInDb(connection);

    // DELETE
    string deleteSql = "DELETE FROM Users WHERE LastName = @LastName";
    affectedRows = await connection.ExecuteAsync(deleteSql, new { LastName = "User" });
    Console.WriteLine($"Deleted {affectedRows} user(s).");
    await ListUsersInDb(connection);
}

static async Task<List<User>> ListUsersInDb(SqlConnection connection)
{
    string sql = "SELECT Id, FirstName, LastName FROM Users";
    var users = (await connection.QueryAsync<User>(sql)).ToList();

    Console.WriteLine("Users in the database:");
    foreach (var user in users)
    {
        Console.WriteLine($"\t{user.FirstName} {user.LastName}");
    }

    Console.WriteLine();

    return users;
}