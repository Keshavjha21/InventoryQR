namespace InventoryQR.Models
{
    public class Product
    {
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class CartItem
    {
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }
    }

    public class Customer
    {
        public string Name { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
    }
}



