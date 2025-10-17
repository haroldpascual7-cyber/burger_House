using BurgerHouse.App;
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

namespace OOP_HW_Hamburgerci
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // You can add code here for label click event if needed.
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Get the user input from text boxes
            string user = textBox1.Text;
            string pass = textBox2.Text;

            // MySQL connection string
            string connStr = "server=localhost;user=root;database=burger_management;port=3306;password=root";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // Query to check if the entered username and password exist in the database
                    string query = "SELECT COUNT(*) FROM user WHERE username = @Username AND password = @Password";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", user);
                        cmd.Parameters.AddWithValue("@Password", pass);

                        int userCount = Convert.ToInt32(cmd.ExecuteScalar());

                        if (userCount > 0)
                        {
                            MessageBox.Show("Login successful!");
                            LoginScreen loginScreen = new LoginScreen();
                            this.Hide();
                            loginScreen.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {
            // Navigate to the signup form when the label is clicked
            signupForm signupForm = new signupForm();
            this.Hide();
            signupForm.Show();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility based on checkbox state
            textBox2.PasswordChar = '*';
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}