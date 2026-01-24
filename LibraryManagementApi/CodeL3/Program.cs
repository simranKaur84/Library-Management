using System;
using System.Data;
using Microsoft.Data.Sqlite;


public class Program
{
    static void Main()
    {
        string connectionString = "Data Source=BookSeller.db;";
        using(SqliteConnection connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            string createCustomerTable = "DROP TABLE IF EXISTS Customer; CREATE TABLE IF NOT EXISTS Customer(" + 
            "CustomerId INTEGER PRIMARY KEY AUTOINCREMENT," + 
            "FirstName TEXT," + 
            "LastName TEXT," + 
            "Email TEXT," + 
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
            
            int customerIdToUpdate = 1;
            string newEmail = "updatedemail@gmail.com";

            string updateCustomerData = "UPDATE Customer " +
            "SET Email = @Email " + 
            "WHERE CustomerId = @CustomerId";

            using (SqliteCommand updateCustomerCmd = new SqliteCommand(updateCustomerData, connection))
            {
                updateCustomerCmd.Parameters.AddWithValue("@Email", newEmail);
                updateCustomerCmd.Parameters.AddWithValue("@CustomerId", customerIdToUpdate);

                int rowsAffected = updateCustomerCmd.ExecuteNonQuery();
             
                if (rowsAffected > 0)
                {
                    Console.WriteLine($"Customer with ID {customerIdToUpdate} updated successfully.");
                }
                else
                {
                    Console.WriteLine($"No customer found with ID {customerIdToUpdate}.");
                }
            } 

            int customerIdToDelete = 1;
            // SQL DELETE statement to delete the customer's record
            string deleteCustomerData = "DELETE FROM Customer WHERE CustomerId = @CustomerId";
            using (SqliteCommand deleteCustomerCmd = new SqliteCommand(deleteCustomerData, connection))
            {   // Set parameter to specify the customer ID to be deleted
            deleteCustomerCmd.Parameters.AddWithValue("@CustomerId", customerIdToDelete);

            // Execute the DELETE statement
            int rowsAffected = deleteCustomerCmd.ExecuteNonQuery();

            if (rowsAffected > 0)
            {
                Console.WriteLine($"Customer with ID {customerIdToDelete} deleted successfully.");
            }
            else
            {
                Console.WriteLine($"No customer found with ID {customerIdToDelete}.");
            }
            }

            connection.Close();
        }
    }
}