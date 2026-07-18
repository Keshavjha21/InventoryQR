using System.Collections.Generic;

namespace InventoryQR.Models
{
    public static class ProductData
    {
        private static List<Product> _products = new List<Product>();

        public static List<Product> GetProducts()
        {
            return _products;
        }

        public static void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public static void UpdateProduct(Product updatedProduct)
        {
            var existing = _products.FirstOrDefault(p => p.SKU == updatedProduct.SKU);
            if (existing != null)
            {
                existing.Name = updatedProduct.Name;
                existing.Price = updatedProduct.Price;
                existing.Stock = updatedProduct.Stock;
                existing.ExpiryDate = updatedProduct.ExpiryDate;
            }
        }

        public static void DeleteProduct(string sku)
        {
            var existing = _products.FirstOrDefault(p => p.SKU == sku);
            if (existing != null)
            {
                _products.Remove(existing);
            }
        }
    }
}
