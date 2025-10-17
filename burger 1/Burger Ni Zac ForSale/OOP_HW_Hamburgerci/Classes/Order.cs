    using System.Collections.Generic;
    using System.Linq;

    namespace BurgerHouse.App.Concrete
    {
        public class Order
        {
            public BurgerMenu SelectedBurgerMenu { get; set; }
            public List<Extras> SelectedExtras { get; set; } = new List<Extras>();  // Initialize as an empty list
            public int NumberofOrderedMenu { get; set; }
            public decimal TotalCost { get; set; }

            // Calculate the cost based on menu and extras
            public void CostCalculation()
            {
                TotalCost = 0;
                TotalCost += SelectedBurgerMenu.Price;

                // Add cost for selected extras
                foreach (var extra in SelectedExtras)
                {
                    TotalCost += extra.ExtraMaterialPrice;
                }

                // Multiply the cost by the number of ordered menus
                TotalCost *= NumberofOrderedMenu;
            }

            // Override ToString to display order details properly
            public override string ToString()
            {
                // Base menu details
                string orderDetails = $"Menu: {SelectedBurgerMenu.MenuName}: ₱{SelectedBurgerMenu.Price:F2}";

                // Include extra materials and their prices if any
                if (SelectedExtras.Count > 0)
                {
                    string extraMaterials = string.Join(", ",
                        SelectedExtras.Select(extra => $"{extra.ExtraMaterialName}: ₱{extra.ExtraMaterialPrice:F2}"));
                    orderDetails += $", Extra Materials: {extraMaterials}";
                }

                // Add the total cost at the end
                orderDetails += $", Quantity : {NumberofOrderedMenu}, Total Cost: ₱{TotalCost:F2}";

                return orderDetails;
            }

        }
    }
