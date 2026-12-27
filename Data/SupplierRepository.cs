using System.Collections.Generic;
using VeikalaUzskaite.Models;
using System;

namespace VeikalaUzskaite.Data;

public static class SupplierRepository
{
    public static List<Supplier> GetAll()
    {
        var list = new List<Supplier>();

        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name, phone, email FROM Suppliers ORDER BY name;";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Supplier
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }
        return list;
    }

    public static void Add(Supplier supplier)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Suppliers (name, phone, email) VALUES (@name, @phone, @email);";
        command.Parameters.AddWithValue("@name", supplier.Name);
        command.Parameters.AddWithValue("@phone", supplier.Phone);
        command.Parameters.AddWithValue("@email", supplier.Email);
        command.ExecuteNonQuery();
    }

    public static void Update(Supplier supplier)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Suppliers SET name = @name, phone = @phone, email = @email WHERE id = @id;";
        command.Parameters.AddWithValue("@name", supplier.Name);
        command.Parameters.AddWithValue("@phone", supplier.Phone);
        command.Parameters.AddWithValue("@email", supplier.Email);
        command.Parameters.AddWithValue("@id", supplier.Id);
        command.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Suppliers WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public static int CountProducts(int supplierId)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Products WHERE supplierId = @id;";
        command.Parameters.AddWithValue("@id", supplierId);
        return Convert.ToInt32(command.ExecuteScalar());



    }
}