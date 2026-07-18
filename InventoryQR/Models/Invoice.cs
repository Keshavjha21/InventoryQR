namespace InventoryQR.Models
{
    public class Invoice
    {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal Total { get; set; }
        public string Id { get; set; } = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
    }
}
