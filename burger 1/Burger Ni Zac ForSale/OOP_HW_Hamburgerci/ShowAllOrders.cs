using BurgerHouse.App.Concrete;
using System;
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
            label3.Text = OrderDetails.TotalOrderQuantity.ToString();
            label2.Text = $"₱{OrderDetails.endorsement:F2}"; // Format as Peso (₱)
            label4.Text = $"₱{OrderDetails.ExtraMaterialIncome:F2}"; // Format as Peso (₱)
            label5.Text = OrderDetails.totalSaleProductQuantity.ToString();

            // Check if the allOrderList is populated and bind it to the ListBox
            if (OrderDetails.allOrderList != null && OrderDetails.allOrderList.Count > 0)
            {
                lsbAllOrders.DataSource = OrderDetails.allOrderList;
                lsbAllOrders.DisplayMember = "ToString";  // Use the ToString method to display order details
            }
            else
            {
                // Handle the case where no orders are available
                MessageBox.Show("No orders to display.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Logic to navigate back to the login screen
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }
    }
}