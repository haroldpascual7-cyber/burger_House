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
    public partial class signupForm : Form
    {
        // In-memory dictionary to store username-email-password combinations
        private static Dictionary<string, (string email, string password)> userDatabase = new Dictionary<string, (string, string)>();

        public signupForm()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Navigate to the Login Form when label5 is clicked
            LoginForm loginForm = new LoginForm();
            this.Hide();
            loginForm.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility based on checkbox state
            textBox3.PasswordChar = '*';
            textBox3.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check if any required fields are empty
            if (String.IsNullOrEmpty(textBox1.Text) || String.IsNullOrEmpty(textBox2.Text) || String.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please Fill The Required Data First", "Message Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }
            else
            {
                string email = textBox2.Text;
                string username = textBox1.Text;
                string password = textBox3.Text;

                // Check if the username already exists in the in-memory dictionary
                if (userDatabase.ContainsKey(username))
                {
                    MessageBox.Show("Username already exists. Please choose another one.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    // Store the new user in the in-memory dictionary
                    userDatabase[username] = (email, password);

                    // MySQL connection string
                    string connStr = "server=localhost;user=root;database=burger_management;port=3306;password=root";

                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connStr))
                        {
                            conn.Open();

                            // Insert the new user into the MySQL database
                            string query = "INSERT INTO user (email, username, password) VALUES (@Email, @Username, @Password)";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@Email", email);
                                cmd.Parameters.AddWithValue("@Username", username);
                                cmd.Parameters.AddWithValue("@Password", password);

                                int rowsAffected = cmd.ExecuteNonQuery();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Sign Up Successful");
                                }
                                else
                                {
                                    MessageBox.Show("Error inserting user data into database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // Navigate to the login screen
                    LoginForm loginForm = new LoginForm();
                    this.Hide();
                    loginForm.ShowDialog();
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Code for handling text change if necessary
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}