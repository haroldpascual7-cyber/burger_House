using BurgerHouse.App.Concrete;
using MySql.Data.MySqlClient;
using OOP_HW_Hamburgerci.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace BurgerHouse.App.Concrete
{
    public partial class OrderDetails : Form
    {
        // Static variables to hold values across instances of the form
        public static decimal ExtraMaterialIncome = 0;
        public static int TotalOrderQuantity = 0;
        public static decimal endorsement = 0;
        public static int totalSaleProductQuantity = 0;

        // Static list to hold all orders
        public static List<Order> allOrderList = new List<Order>();

        public OrderDetails()
        {
            InitializeComponent();
        }

        private void OrderDetail_Load(object sender, EventArgs e)
        {
            // Set up burger menu and extras if available
            if (LoginScreen.burgerMenuList != null)
                cmbMenu.DataSource = LoginScreen.burgerMenuList;

            // Dynamically create checkboxes for extras
            if (LoginScreen.ExtraMaterialList != null)
            {
                foreach (Extras extra in LoginScreen.ExtraMaterialList)
                {
                    CheckBox chkExtra = new CheckBox()
                    {
                        Height = 20,
                        Width = 120,
                        Text = $"{extra.ExtraMaterialName} ₱{extra.ExtraMaterialPrice:F2}", // Displaying Peso (₱) sign
                        Tag = extra
                    };
                    flpExtras.Controls.Add(chkExtra);
                }
            }
        }

        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            Order currentOrder = new Order();
            currentOrder.SelectedBurgerMenu = (BurgerMenu)cmbMenu.SelectedItem;

            if (currentOrder.SelectedBurgerMenu == null)
            {
                MessageBox.Show("Please select a burger menu.");
                return;
            }

            currentOrder.SelectedExtras = new List<Extras>();
            foreach (CheckBox chkExtra in flpExtras.Controls)
            {
                if (chkExtra.Checked)
                    currentOrder.SelectedExtras.Add((Extras)chkExtra.Tag);
            }

            // Ensure valid quantity
            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }
            currentOrder.NumberofOrderedMenu = (int)nudQuantity.Value;

            currentOrder.CostCalculation();

            // Update static variables
            ExtraMaterialIncome += currentOrder.SelectedExtras.Sum(extra => extra.ExtraMaterialPrice);
            TotalOrderQuantity += currentOrder.NumberofOrderedMenu;
            endorsement += currentOrder.TotalCost;
            totalSaleProductQuantity += currentOrder.NumberofOrderedMenu;

            // Add the order to the list
            allOrderList.Add(currentOrder);

            // Insert the order data into the database
            DatabaseConnection.InsertIntoAllOverData(
                currentOrder.SelectedBurgerMenu.MenuName,
                currentOrder.SelectedBurgerMenu.Price,
                string.Join(",", currentOrder.SelectedExtras.Select(extra => extra.ExtraMaterialName)),
                currentOrder.SelectedExtras.Sum(extra => extra.ExtraMaterialPrice),
                currentOrder.TotalCost
            );

            // Update the listbox
            lsbOrders.Items.Add(currentOrder);
        }

        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            // Change total cost to show Peso sign (₱)
            DialogResult complete = MessageBox.Show("Total Cost: " + endorsement.ToString("₱0.00") + "\nWould you like to complete this order?", "Order Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (complete == DialogResult.Yes)
            {
                // Clear orders and reset variables after completion
                lsbOrders.Items.Clear();
                ExtraMaterialIncome = 0;
                TotalOrderQuantity = 0;
                endorsement = 0;
                totalSaleProductQuantity = 0;
                MessageBox.Show("Order Completed");
            }
            else
            {
                MessageBox.Show("You're redirected to Main Screen.");
            }
        }

        private void btnShowAllOrders_Click(object sender, EventArgs e)
        {
            // Display order summary in the labels with Peso sign (₱)
            label3.Text = OrderDetails.TotalOrderQuantity.ToString();
            label2.Text = $"₱{OrderDetails.endorsement:F2}"; // Format the total cost as Peso (₱)
            label4.Text = $"₱{OrderDetails.ExtraMaterialIncome:F2}"; // Format the extra material income as Peso (₱)

            // Update the listbox with all orders
            lsbOrders.DataSource = OrderDetails.allOrderList;  // Correct ListBox name
            lsbOrders.DisplayMember = "ToString"; // Display the order details via ToString() method in the Order class
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Logic for going back to the login screen
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}