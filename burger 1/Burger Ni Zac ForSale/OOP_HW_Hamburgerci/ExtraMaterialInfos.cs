using BurgerHouse.App.Concrete;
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

                // Add the new ExtraMaterial to the list in LoginScreen
                LoginScreen.ExtraMaterialList.Add(extraMaterial);

                // Show success message
                MessageBox.Show("Successfully saved the extra material.", "Extra Material", MessageBoxButtons.OK, MessageBoxIcon.Information);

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