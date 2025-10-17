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
            // Check if there are any menu items or extra materials before opening OrderDetails
            if (LoginScreen.burgerMenuList.Count == 0 || LoginScreen.ExtraMaterialList.Count == 0)
            {
                // Show message if no menu or extras are added yet
                MessageBox.Show("Please add a menu product and at least one extra material before placing an order.", "No Products Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;  // Do not open OrderDetails if conditions are not met
            }

            // If the lists are not empty, open the OrderDetails form
            OrderDetails orderDetail = new OrderDetails();
            this.Hide();
            orderDetail.Show();
        }

        private void OrderInformation_Click(object sender, EventArgs e)
        {
            ListAllOrders ShowShoppingCart = new ListAllOrders();
            this.Hide();
            ShowShoppingCart.Show();
        }

        private void NewMenu_Click(object sender, EventArgs e)
        {
            MenuInfos AddNewMenu = new MenuInfos();
            this.Hide();
            AddNewMenu.Show();

        }

        private void NewExtraMaterial_Click(object sender, EventArgs e)
        {
            ExtraMaterialInfos extraMaterialInfos = new ExtraMaterialInfos();
            this.Hide();
            extraMaterialInfos.Show();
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
