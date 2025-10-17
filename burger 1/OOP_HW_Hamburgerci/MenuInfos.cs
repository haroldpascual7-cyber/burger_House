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
            BurgerMenu burgerAddNewMenu = new BurgerMenu
            {
                MenuName = txtMenuName.Text,           // Get the menu name
                Price = Convert.ToDecimal(nudMenuPrice.Value), // Get the price
            };

            // MySQL connection string
            string connectionString = "Server=localhost;Database=burger_management;Uid=root;Pwd=root;";

            try
            {
                // Create a connection to the MySQL database
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to insert the new menu item
                    string query = "INSERT INTO menu (menu_name, menu_price) VALUES (@menuName, @menuPrice)";

                    // Create MySQL command with parameters
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Add parameters to the command
                        cmd.Parameters.AddWithValue("@menuName", burgerAddNewMenu.MenuName);
                        cmd.Parameters.AddWithValue("@menuPrice", burgerAddNewMenu.Price);

                        // Execute the command to insert the data
                        cmd.ExecuteNonQuery();
                    }
                }

                // Show success message
                MessageBox.Show("Menu saved successfully to the database.", "Burger Menu", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear fields after saving
                nudMenuPrice.Value = 0;       // Reset the price
                txtMenuName.Clear();          // Clear the menu name
            }
            catch (Exception ex)
            {
                // Show error message if there is a problem with the connection or query
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }

        private void nudMenuPrice_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}