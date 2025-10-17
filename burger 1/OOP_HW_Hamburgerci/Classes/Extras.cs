namespace BurgerHouse.App.Concrete
{
    public class Extras
    {
        public string ExtraMaterialName { get; set; }
        public decimal ExtraMaterialPrice { get; set; }
        public int Quantity { get; set; } = 1;

        public override string ToString()
        {
            return $"{ExtraMaterialName} - ₱{ExtraMaterialPrice:F2}";
        }
    }
}
