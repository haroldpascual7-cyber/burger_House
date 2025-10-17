using BurgerHouse.App.Concrete;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BurgerHouse.App
{
    public partial class LoginScreen : Form
    {
        public static List<BurgerMenu> burgerMenuList = new List<BurgerMenu>();
        public static List<Extras> ExtraMaterialList = new List<Extras>();

        public LoginScreen()
        {
            InitializeComponent();
        }

        private void NewOrder_Click(object sender, EventArgs e)
        {
            
            OrderDetails orderDetails = new OrderDetails();
            this.Hide();
            orderDetails.Show();
        }

        private void OrderInformation_Click(object sender, EventArgs e)
        {
            ListAllOrders listAllOrders = new ListAllOrders();
            this.Hide();
            listAllOrders.Show();
        }

        private void NewMenu_Click(object sender, EventArgs e)
        {
            OpenForm(new MenuInfos());
        }

        private void NewExtraMaterial_Click(object sender, EventArgs e)
        {
            OpenForm(new ExtraMaterialInfos());
        }

        // Helper method to navigate between forms
        private void OpenForm(Form form)
        {
            this.Hide();
            form.Show();
        }

        private void LoginScreen_Load(object sender, EventArgs e)
        {

        }

        private void OrdersManagementStrip_Click(object sender, EventArgs e)
        {

        }

        private void MaterialManagement_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }
    }
}