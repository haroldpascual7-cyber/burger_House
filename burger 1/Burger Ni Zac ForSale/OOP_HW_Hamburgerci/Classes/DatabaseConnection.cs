using BurgerHouse.App.Concrete;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_HW_Hamburgerci.Classes
{
    internal class DatabaseConnection
    {
        // Connection string for MySQL database
        private static string connectionString = ConfigurationManager.ConnectionStrings["BurgerHouseDB"].ConnectionString;

        // Method to open a MySQL connection
        private static MySqlConnection OpenConnection()
        {
            MySqlConnection connection = new MySqlConnection(connectionString);
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
            return connection;
        }

        // Insert data into alloverdata table
        public static void InsertIntoAllOverData(string menu, decimal priceMenu, string extraMenu, decimal extraMenuPrice, decimal totalPrice)
        {
            using (MySqlConnection connection = OpenConnection())
            {
                if (connection == null)
                    return;

                string query = "INSERT INTO alloverdata (menu, pricemenu, extraMenu, extraMenuPrice, totalPrice) VALUES (@menu, @priceMenu, @extraMenu, @extraMenuPrice, @totalPrice)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@menu", menu);
                command.Parameters.AddWithValue("@priceMenu", priceMenu);
                command.Parameters.AddWithValue("@extraMenu", extraMenu);
                command.Parameters.AddWithValue("@extraMenuPrice", extraMenuPrice);
                command.Parameters.AddWithValue("@totalPrice", totalPrice);

                try
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Data inserted into alloverdata table.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting data: {ex.Message}");
                }
            }
        }

        // Insert data into extramenudata table
        public static void InsertIntoExtraMenuData(string extraMenu, decimal extraMenuPrice, decimal total)
        {
            using (MySqlConnection connection = OpenConnection())
            {
                if (connection == null)
                    return;

                string query = "INSERT INTO extramenudata (extraMenu, extraMenuPrice, total) VALUES (@extraMenu, @extraMenuPrice, @total)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@extraMenu", extraMenu);
                command.Parameters.AddWithValue("@extraMenuPrice", extraMenuPrice);
                command.Parameters.AddWithValue("@total", total);

                try
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Data inserted into extramenudata table.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting data: {ex.Message}");
                }
            }
        }

        // Insert data into menudata table
        public static void InsertIntoMenuData(string menu, decimal priceMenu, decimal total)
        {
            using (MySqlConnection connection = OpenConnection())
            {
                if (connection == null)
                    return;

                string query = "INSERT INTO menudata (menu, priceMenu, total) VALUES (@menu, @priceMenu, @total)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@menu", menu);
                command.Parameters.AddWithValue("@priceMenu", priceMenu);
                command.Parameters.AddWithValue("@total", total);

                try
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Data inserted into menudata table.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error inserting data: {ex.Message}");
                }
            }
        }

        // Retrieve all orders from the alloverdata table
        public static List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();

            using (MySqlConnection connection = OpenConnection())
            {
                if (connection == null)
                    return orders;

                string query = "SELECT * FROM alloverdata";
                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Order order = new Order
                    {
                        SelectedBurgerMenu = new BurgerMenu
                        {
                            MenuName = reader["menu"].ToString(),
                            Price = Convert.ToDecimal(reader["pricemenu"]),
                        },
                        SelectedExtras = new List<Extras>
                        {
                            new Extras
                            {
                                ExtraMaterialName = reader["extraMenu"].ToString(),
                                ExtraMaterialPrice = Convert.ToDecimal(reader["extraMenuPrice"]),
                            }
                        },
                        TotalCost = Convert.ToDecimal(reader["totalPrice"]),
                    };
                    orders.Add(order);
                }
            }
            return orders;
        }
    }
}