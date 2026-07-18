using InventoryQR.Models;

namespace InventoryQR.Services
{
    public static class FakeProductService
    {
        public static List<Product> Products { get; set; } = new List<Product>
        {
            new Product { SKU = "P001", Name = "Milk 1L", Price = 45, Stock = 50, ExpiryDate = DateTime.Now.AddDays(7) },
            new Product { SKU = "P002", Name = "Rice 5kg", Price = 280, Stock = 30, ExpiryDate = DateTime.Now.AddMonths(12) },
            new Product { SKU = "P003", Name = "Soap Pack", Price = 120, Stock = 100, ExpiryDate = DateTime.Now.AddYears(1) },
            new Product { SKU = "P004", Name = "Cold Drink 2L", Price = 90, Stock = 20, ExpiryDate = DateTime.Now.AddMonths(3) }
        };
    }
}


