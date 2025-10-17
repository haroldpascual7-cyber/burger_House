using BurgerHouse.App.Concrete;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace BurgerHouse.App
{
    public partial class ExtraMaterialInfos : Form
    {
        public ExtraMaterialInfos()
        {
            InitializeComponent();
        }

        private void btnSaveExtraMaterial_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtExtraMaterialName.Text) || nudExtraPrice.Value <= 0)
                {
                    MessageBox.Show("Please fill in all fields correctly.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create a new ExtraMaterial object
                Extras extraMaterial = new Extras
                {
                    ExtraMaterialName = txtExtraMaterialName.Text,
                    ExtraMaterialPrice = nudExtraPrice.Value
                };

                // MySQL connection string
                string connectionString = "Server=localhost;Database=burger_management;Uid=root;Pwd=root;";

                // Create a connection to the MySQL database
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to insert the new extra material
                    string query = "INSERT INTO extra_materials (extra_materials_name, extra_materials_price) VALUES (@name, @price)";

                    // Create MySQL command with parameters
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Add parameters to the command
                        cmd.Parameters.AddWithValue("@name", extraMaterial.ExtraMaterialName);
                        cmd.Parameters.AddWithValue("@price", extraMaterial.ExtraMaterialPrice);

                        // Execute the command to insert the data
                        cmd.ExecuteNonQuery();
                    }
                }

                // Show success message
                MessageBox.Show("Successfully saved the extra material to the database.", "Extra Material", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset fields after saving
                txtExtraMaterialName.Clear();
                nudExtraPrice.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExtraMaterialInfos_Load(object sender, EventArgs e)
        {
            // Optional: Show a message when the form is loaded
            // MessageBox.Show("Form Loaded");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }
    }
}