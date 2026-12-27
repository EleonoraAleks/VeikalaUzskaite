using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using VeikalaUzskaite.Models;

namespace VeikalaUzskaite.Data;


public class ProductRepository
{
    public static List<Product> GetAll()
    {
        var products = new List<Product>();

        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            SELECT p.id, p.name, p.categoryId, p.supplierId, p.purchasePrice, p.price, 
                   p.quantity, p.minQuantity, p.discount, p.expiryDate, 
                   c.name, s.name
            FROM Products p
            JOIN Categories c ON c.id = p.categoryId
            JOIN Suppliers s ON s.id = p.supplierId
            ORDER BY p.id;";
        
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                CategoryId = reader.GetInt32(2),
                SupplierId = reader.GetInt32(3),
                PurchasePrice = reader.GetDouble(4),
                Price = reader.GetDouble(5),
                Quantity = reader.GetInt32(6),
                MinQuantity = reader.GetInt32(7),
                Discount = reader.GetInt32(8),
                ExpiryDate = reader.IsDBNull(9) ? null : DateTime.Parse(reader.GetString(9)),
                CategoryName = reader.GetString(10),
                SupplierName = reader.GetString(11)
            });
        }
        
        return products;
        
    }

    public static void Add(Product product)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
            INSERT INTO Products (name, categoryId, supplierId, purchasePrice, price, quantity, minQuantity, discount, expiryDate)
                                  VALUES (@name, @cat, @sup, @buy, @price, @qty, @min, @disc, @expiry);";
        FillParameters(command, product);
        command.ExecuteNonQuery();
    }

    public static void Update(Product product)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
                UPDATE Products SET 
                name = @name, categoryId = @cat, supplierId = @sup, purchasePrice = @buy, price = @price,
                quantity = @qty, minQuantity = @min, discount = @disc, expiryDate = @expiry 
                WHERE id = @id;";   
        FillParameters(command, product);
        command.Parameters.AddWithValue("@id", product.Id);
        command.ExecuteNonQuery();
    }

    public static void Delete(int id)
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public static int DeleteOutOfStock()
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE quantity = 0;";
        return command.ExecuteNonQuery();
    }
        
    public static int DeleteExpired()
    {
        using var connection = Database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE expiryDate IS NOT NULL AND expiryDate < date('now');";
        return command.ExecuteNonQuery();
    }
    

    private static void FillParameters(SqliteCommand command, Product p)
    {
        command.Parameters.AddWithValue("@name", p.Name);
        command.Parameters.AddWithValue("@cat", p.CategoryId);
        command.Parameters.AddWithValue("@sup", p.SupplierId);
        command.Parameters.AddWithValue("@buy", p.PurchasePrice);
        command.Parameters.AddWithValue("@price", p.Price);
        command.Parameters.AddWithValue("@qty", p.Quantity);
        command.Parameters.AddWithValue("@min", p.MinQuantity);
        command.Parameters.AddWithValue("@disc", p.Discount);
        command.Parameters.AddWithValue("@expiry", (object?)p.ExpiryDate?.ToString("yyyy-MM-dd") ?? DBNull.Value);
    }
}