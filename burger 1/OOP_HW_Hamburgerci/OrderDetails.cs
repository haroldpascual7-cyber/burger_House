using BurgerHouse.App.Concrete;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace BurgerHouse.App.Concrete
{
    public partial class OrderDetails : Form
    {
        public static decimal ExtraMaterialIncome = 0;
        public static int TotalOrderQuantity = 0;
        public static decimal endorsement = 0;
        public static int totalSaleProductQuantity = 0;

        public static List<Order> allOrderList = new List<Order>();
        public static List<BurgerMenu> burgerMenuList = new List<BurgerMenu>();
        public static List<Extras> extraMaterialList = new List<Extras>();

        public OrderDetails()
        {
            InitializeComponent();
        }

        private void OrderDetail_Load(object sender, EventArgs e)
        {
            string connectionString = "Server=localhost;Database=burger_management;Uid=root;Pwd=root;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string menuQuery = "SELECT menu_name, menu_price FROM menu";
                    using (MySqlCommand cmd = new MySqlCommand(menuQuery, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            burgerMenuList.Clear();
                            while (reader.Read())
                            {
                                burgerMenuList.Add(new BurgerMenu
                                {
                                    MenuName = reader.GetString("menu_name"),
                                    Price = reader.GetDecimal("menu_price")
                                });
                            }
                        }
                    }

                    string extraMaterialQuery = "SELECT extra_materials_name, extra_materials_price FROM extra_materials";
                    using (MySqlCommand cmd = new MySqlCommand(extraMaterialQuery, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            extraMaterialList.Clear();
                            while (reader.Read())
                            {
                                extraMaterialList.Add(new Extras
                                {
                                    ExtraMaterialName = reader.GetString("extra_materials_name"),
                                    ExtraMaterialPrice = reader.GetDecimal("extra_materials_price")
                                });
                            }
                        }
                    }
                }

                cmbMenu.DataSource = burgerMenuList;
                // No need for DisplayMember — ToString() will be used automatically

                flpExtras.Controls.Clear();
                foreach (Extras extra in extraMaterialList)
                {
                    CheckBox chkExtra = new CheckBox()
                    {
                        Height = 20,
                        Width = 160,
                        Text = $"{extra.ExtraMaterialName} ₱{extra.ExtraMaterialPrice:F2}",
                        Tag = extra
                    };
                    flpExtras.Controls.Add(chkExtra);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            currentOrder.NumberofOrderedMenu = (int)nudQuantity.Value;
            currentOrder.CostCalculation();

            ExtraMaterialIncome += currentOrder.SelectedExtras.Sum(extra => extra.ExtraMaterialPrice);
            TotalOrderQuantity += currentOrder.NumberofOrderedMenu;
            endorsement += currentOrder.TotalCost;
            totalSaleProductQuantity += currentOrder.NumberofOrderedMenu;

            allOrderList.Add(currentOrder);
            lsbOrders.Items.Add(currentOrder);
        }

        private void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            string transactionDetails = "Order Details:\n";
            decimal totalAmount = 0;

            foreach (var order in allOrderList)
            {
                decimal orderTotal = order.TotalCost;
                transactionDetails += $"{order.SelectedBurgerMenu.MenuName} x{order.NumberofOrderedMenu} - ₱{orderTotal:F2}\n";

                if (order.SelectedExtras.Count > 0)
                {
                    foreach (var extra in order.SelectedExtras)
                    {
                        transactionDetails += $"    {extra.ExtraMaterialName} x{extra.Quantity} - ₱{extra.ExtraMaterialPrice:F2}\n";
                    }
                }
                transactionDetails += "\n";
                totalAmount += orderTotal;
            }

            transactionDetails += $"\nTotal Transaction Amount: ₱{totalAmount:F2}";

            string connectionString = "Server=localhost;Database=burger_management;Uid=root;Pwd=root;";
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO sales (transaction) VALUES (@transaction)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@transaction", transactionDetails);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Order Completed and saved to database!\nTotal Amount: ₱{totalAmount:F2}");

                    lsbOrders.Items.Clear();
                    ExtraMaterialIncome = 0;
                    TotalOrderQuantity = 0;
                    endorsement = 0;
                    totalSaleProductQuantity = 0;
                    allOrderList.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while saving the order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnShowAllOrders_Click(object sender, EventArgs e)
        {
            label3.Text = OrderDetails.TotalOrderQuantity.ToString();
            label2.Text = $"₱{OrderDetails.endorsement:F2}";
            label4.Text = $"₱{OrderDetails.ExtraMaterialIncome:F2}";

            lsbOrders.DataSource = null;
            lsbOrders.DataSource = OrderDetails.allOrderList;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoginScreen loginScreen = new LoginScreen();
            this.Hide();
            loginScreen.Show();
        }
    }
}