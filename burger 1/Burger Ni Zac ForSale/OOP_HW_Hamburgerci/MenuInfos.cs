using BurgerHouse.App.Concrete;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BurgerHouse.App
{
    public partial class MenuInfos : Form
    {
        private string connectionString = "Server=localhost;Database=burgerhouse;Uid=root;Pwd=harold0328;";

        public MenuInfos()
        {
            InitializeComponent();
        }

        private void btnSaveMenu_Click(object sender, EventArgs e)
        {
            // Check if the price is greater than 0
            if (nudMenuPrice.Value <= 0)
            {
                MessageBox.Show("Please enter a valid price greater than 0.", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Prevent further processing if price is invalid
            }

            // Create new BurgerMenu object
            string menuName = txtMenuName.Text;
            decimal price = Convert.ToDecimal(nudMenuPrice.Value);

            // Insert into the database
            InsertMenuIntoDatabase(menuName, price);

            // Show success message
            MessageBox.Show("Menu saved successfully.", "Burger Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear fields after saving
            nudMenuPrice.Value = 0;       // Reset the price
            txtMenuName.Clear();          // Clear the menu name
        }

        private void InsertMenuIntoDatabase(string menuName, decimal price)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "INSERT INTO menudata (menu, priceMenu) VALUES (@menuName, @price)";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@menuName", menuName);
                        cmd.Parameters.AddWithValue("@price", price);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Menu data inserted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Menu data insertion failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // You can add logic here if necessary
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Logic to navigate back to the login screen
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }

        private void nudMenuPrice_ValueChanged(object sender, EventArgs e)
        {
            // You can add any additional logic for when the price is changed, if necessary
        }
    }
}