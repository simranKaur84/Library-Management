using System;
using System.Data;
using Microsoft.Data.Sqlite;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Console.WriteLine("CURRENT DIRECTORY:");
// Console.WriteLine(Directory.GetCurrentDirectory());

// var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "BookSeller.db");
// Console.WriteLine($"DB PATH: {dbPath}");

// using var conn = new SqliteConnection($"Data Source={dbPath}");
// conn.Open();

// using var cmd = conn.CreateCommand();
// cmd.CommandText = "CREATE TABLE IF NOT EXISTS Test (Id INTEGER);";
// cmd.ExecuteNonQuery();

// Console.WriteLine("SQLite executed successfully");

string connectionString = "Data Source=BookSeller.db;Version=3;";
using(SqliteConnection connection = new SqliteConnection(connectionString))
{
    connection.Open();

    string createCustomerTable = "CREATE TABLE IF NOT EXISTS Customer(" + 
    "CustomerId INTEGER PRIMARY KEY AUTOINCREMENT," + 
    "FirstName TEXT," + 
    "LastName TEXT," + 
    "Email TEXT" + 
    "Phone TEXT," + 
    "Address TEXT)";

    using (SqliteCommand cmd = new SqliteCommand(createCustomerTable, connection))
    {
        cmd.ExecuteNonQuery();
    }
    Console.WriteLine("Table created successfully");

    string insertCustomerData = "INSERT INTO Customer " + 
    "(FirstName, LastName, Email, Phone, Address) VALUES " + 
    "('John', 'Doe', 'Johndoe@gmail.com', '644-007-3267', 'Vancouver, BC'), " + 
    "('Jessica', 'Singh', 'jessicasingh23@gmail.com', '667-477-3907', 'Vancouver, BC'), " + 
    "('Gursimran', 'Kaur', 'gursimrankaur23@gmail.com', '609-907-5677', 'Vancouver, BC') ";

    using (SqliteCommand insertCustomerCmd = new SqliteCommand(insertCustomerData, connection))
    {
        insertCustomerCmd.ExecuteNonQuery();
    } 

    string selectCustomerData = "SELECT * FROM Customer";
    using (SqliteCommand selectCmd = new SqliteCommand(selectCustomerData, connection))
    {
        using (SqliteDataReader reader = selectCmd.ExecuteReader())
        {
                while (reader.Read())
                {
                int customerId = reader.GetInt32(reader.GetOrdinal("CustomerId"));
                string firstName = reader.GetString(reader.GetOrdinal("FirstName"));
                string lastName = reader.GetString(reader.GetOrdinal("LastName"));
                string email = reader.GetString(reader.GetOrdinal("Email"));
                string phone = reader.GetString(reader.GetOrdinal("Phone"));
                string address = reader.GetString(reader.GetOrdinal("Address"));
        
                // Display retrieved data
                Console.WriteLine($"Customer ID: {customerId}");
                Console.WriteLine($"Name: {firstName} {lastName}");
                Console.WriteLine($"Email: {email}");
                Console.WriteLine($"Phone: {phone}");
                Console.WriteLine($"Address: {address}");
                }
        }
    }
    
    connection.Close();
}