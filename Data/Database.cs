using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace VeikalaUzskaite.Data;

public static class Database
{
    public static string DbPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "VeikalaUzskaite", "veikals.db");

    public static SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection($"Data Source={DbPath}") ;
        connection.Open();
        return connection;
    }

    public static void Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public static void Initialize()
    {
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(DbPath)!);
        
        using var connection = OpenConnection();
        Execute(connection, "PRAGMA foreign_keys = ON;");
        
        Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Categories(
                    id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    name     TEXT NOT NULL UNIQUE CHECK(length(name) <= 30),
                    description TEXT CHECK (length(description) <= 100)
                );
                
                  CREATE TABLE IF NOT EXISTS Suppliers(
                    id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    name     TEXT NOT NULL CHECK(length(name) <= 50),
                    phone    TEXT CHECK (length(phone) <= 20),
                    email    TEXT CHECK (length(email) <= 50)
                );
                
                   CREATE TABLE IF NOT EXISTS Products(
                    id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    name     TEXT NOT NULL CHECK (length(name) <= 50),
                    categoryID INTEGER NOT NULL REFERENCES Categories(id),
                    supplierID INTEGER NOT NULL REFERENCES Suppliers(id),
                    purchasePrice REAL NOT NULL CHECK (purchasePrice > 0),
                    price REAL NOT NULL CHECK (price > 0),
                    quantity INTEGER NOT NULL CHECK (quantity >= 0),
                    minQuantity INTEGER NOT NULL CHECK (minQuantity >= 0),
                    discount INTEGER NOT NULL DEFAULT 0 CHECK (discount BETWEEN 0 AND 100),
                    expiryDate TEXT  
                );");

        if (CountRows(connection, "Categories") == 0)
        {
            InsertSampleData(connection);
        }
    }
    
    private static void InsertSampleData(SqliteConnection connection)
    {
        Execute(connection, @"
            INSERT INTO Categories (name) VALUES 
            ('Piena produkti'),
            ('Dzērieni'),
            ('Maize izstrādājumi'),
            ('Sadzīves ķīmija'),
            ('Augļi un dārzeņi');

            INSERT INTO Suppliers (name, phone, email) VALUES
            ('Piena Ceļš', '+371 20000001', 'info@pienacels.example'),
            ('Dzērienu Pasaule', '+371 20000002', 'info@dzerieni.example'),
            ('Maizes Cepļi', '+371 20000003', 'info@maizescepli.example'),
            ('Tīrā Māja', '+371 20000004', 'info@tiramaja.example'),
            ('Zaļais Lauks', '+371 20000005', 'info@zalaislauks.example');");
        
        Execute(connection, @"
        INSERT INTO Products (name, categoryId, supplierId, purchasePrice, price, quantity, minQuantity, discount, expiryDate)
        VALUES
                ('Piens 2,5% 1L',               1, 1, 0.65, 0.99,  40, 15,  0, date('now', '+5 days')),
                ('Jogurts ar zemenēm',          1, 1, 0.35, 0.59,   8, 12, 10, date('now', '+2 days')),
                ('Siers Holandes',              1, 1, 5.20, 7.49,  12,  5,  0, date('now', '+20 days')),
                ('Minerālūdens 1,5L',           2, 2, 0.28, 0.55, 120, 40,  0, date('now', '+180 days')),
                ('Ābolu sula 1L',               2, 2, 0.80, 1.35,  30, 20,  0, date('now', '+90 days')),
                ('Kola 2L',                     2, 2, 0.95, 1.69,   0, 24,  0, date('now', '+120 days')),
                ('Rupjmaize',                   3, 3, 0.70, 1.25,  25, 10,  0, date('now', '-1 days')),
                ('Baltmaize',                   3, 3, 0.60, 1.10,  18, 10,  0, date('now', '+3 days')),
                ('Veļas pulveris 3kg',          4, 4, 6.50, 9.99,  14,  6, 15, NULL),
                ('Trauku mazgāšanas līdzeklis', 4, 4, 1.10, 1.89,   4,  8,  0, NULL),
                ('Āboli 1kg',                   5, 5, 0.90, 1.49,  60, 20,  0, date('now', '+10 days')),
                ('Burkāni 1kg',                 5, 5, 0.40, 0.79,  45, 15,  0, date('now', '-3 days'));");
    }

    public static int CountProducts()
    {
        using var connection = OpenConnection();
        return CountRows(connection, "Products");
    }

    private static int CountRows(SqliteConnection connection, string table)
    {
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT COUNT(*) FROM {table};";
        return Convert.ToInt32(command.ExecuteScalar());
    }
}