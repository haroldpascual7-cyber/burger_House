using BurgerHouse.App.Concrete;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BurgerHouse.App
{
    public partial class ListAllOrders : Form
    {
        public ListAllOrders()
        {
            InitializeComponent();
        }

        private void ListAllOrders_Load(object sender, EventArgs e)
        {
            // Ensure all static members of OrderDetails are accessible before binding to the labels
            

            // Check if the allOrderList is populated and bind it to the ListBox
            if (OrderDetails.allOrderList != null && OrderDetails.allOrderList.Count > 0)
            {
                lsbAllOrders.DataSource = OrderDetails.allOrderList;
                lsbAllOrders.DisplayMember = "ToString";  // Use the ToString method to display order details
            }
            else
            {
                // Handle the case where no orders are available
               
            }

            // Call the method to display sales transactions from the database
            DisplayAllSalesTransactions();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Logic to navigate back to the login screen
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }

        // Method to insert a transaction into the sales database
        private void InsertTransactionIntoSales(Order currentOrder, int customerId)
        {
            string connectionString = "Server=localhost;Database=burger_management;Uid=root;Pwd=root;";

            // Insert sale details into the sales_transactions table
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // SQL query to insert transaction details
                    string query = "INSERT INTO sales_transactions (saleDate, totalAmount, totalQuantity, customerId) " +
                                   "VALUES (@saleDate, @totalAmount, @totalQuantity, @customerId)";

                    // Create MySQL command with parameters
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleDate", DateTime.Now);  // Set current date and time
                        cmd.Parameters.AddWithValue("@totalAmount", currentOrder.TotalCost); // Total cost of the order
                        cmd.Parameters.AddWithValue("@totalQuantity", currentOrder.NumberofOrderedMenu); // Total items ordered
                        cmd.Parameters.AddWithValue("@customerId", customerId); // Customer ID

                        // Execute the command to insert the sale record
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Sale transaction has been successfully recorded.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while inserting the transaction: {ex.Message}");
                }
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            // Code for handling the enter event
        }

        // Method to display all sales transactions in the ListBox
        private void DisplayAllSalesTransactions()
        {
            string connectionString = "Server=localhost;Database=burger_management;Uid=root;Pwd=root;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to retrieve all sales transactions (selecting the 'transaction' column)
                    string query = "SELECT * FROM sales";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            // Create a list to hold all sales transactions
                            List<string> salesList = new List<string>();

                            // Read each row and display the transaction data
                            while (reader.Read())
                            {
                                // Format each row as a string
                                string saleDetails = $"Sale ID: {reader["idsales"]}, Transaction: {reader["transaction"]}";
                                salesList.Add(saleDetails);
                            }

                            // Display sales transactions in the ListBox
                            lsbAllOrders.DataSource = salesList;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while retrieving the transactions: {ex.Message}");
            }
        }
    }
}