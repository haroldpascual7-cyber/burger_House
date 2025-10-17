namespace BurgerHouse.App.Concrete
{
    public class BurgerMenu
    {
        public string MenuName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; } // New property for Quantity
        public override string ToString()
        {
            return $"{MenuName} ₱{Price}";
        }
    }
}