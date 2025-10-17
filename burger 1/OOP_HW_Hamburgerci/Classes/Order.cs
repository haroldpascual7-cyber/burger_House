using System.Collections.Generic;
using System.Linq;

namespace BurgerHouse.App.Concrete
{
    public class Order
    {
        public BurgerMenu SelectedBurgerMenu { get; set; }
        public List<Extras> SelectedExtras { get; set; }
        public int NumberofOrderedMenu { get; set; }
        public decimal TotalCost { get; set; }

        public Order()
        {
            SelectedExtras = new List<Extras>();
        }

        
        public void CostCalculation()
        {
            decimal totalPrice = SelectedBurgerMenu.Price * NumberofOrderedMenu;
            foreach (var extra in SelectedExtras)
            {
                totalPrice += extra.ExtraMaterialPrice;
            }
            TotalCost = totalPrice;
        }
          
       
        public override string ToString()
        {
            string orderDetails = $"{SelectedBurgerMenu.MenuName} ₱{SelectedBurgerMenu.Price:F2}";

            if (SelectedExtras.Count > 0)
            {
                string extraMaterials = string.Join(", ", SelectedExtras.Select(extra => $"{extra.ExtraMaterialName}: ₱{extra.ExtraMaterialPrice:F2}"));
                orderDetails += $", Extras: {extraMaterials}";
            }

            orderDetails += $", Quantity: {NumberofOrderedMenu}, Total Price: ₱{TotalCost:F2}";
            return orderDetails;
        }

        
    }
}