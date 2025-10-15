namespace StockManagementSystem.Models
{
    public class Peripheral
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // e.g., Keyboard, Mouse, Monitor
        public int QuantitylnStock { get; set; }
        public decimal Price { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
