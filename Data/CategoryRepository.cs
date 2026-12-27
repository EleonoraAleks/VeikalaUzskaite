using System.Collections.Generic;
using VeikalaUzskaite.Models;
using System;

namespace VeikalaUzskaite.Data;

public static class CategoryRepository
{
    public static List<Category> GetAll()
    {
        var list = new List<Category>();

        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name, description FROM Categories ORDER BY name;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Category
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2)
            });
        }
        return list;
    }
    
    public static void Add(Category category)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Categories (name, description) VALUES (@name, @desc);";
        command.Parameters.AddWithValue("@name", category.Name);
        command.Parameters.AddWithValue("@desc", category.Description);
        command.ExecuteNonQuery();
    }
    
    public static void Update(Category category)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Categories SET name = @name, description = @desc WHERE id = @id;";
        command.Parameters.AddWithValue("@name", category.Name);
        command.Parameters.AddWithValue("@desc", category.Description);
        command.Parameters.AddWithValue("@id", category.Id);
        command.ExecuteNonQuery();
    }
    
    public static void Delete(int id)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Categories WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }
    
    public static int CountProducts(int categoryId)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Products WHERE categoryId = @id;";
        command.Parameters.AddWithValue("@id", categoryId);
        return Convert.ToInt32(command.ExecuteScalar());
    }
}