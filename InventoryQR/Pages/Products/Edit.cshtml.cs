using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InventoryQR.Models;

namespace InventoryQR.Pages.Products
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public Product Product { get; set; } = new();

        public void OnGet(string sku)
        {
            var products = ProductData.GetProducts();
            Product = products.FirstOrDefault(p => p.SKU == sku) ?? new Product();
        }

        public IActionResult OnPost()
        {
            var products = ProductData.GetProducts();
            var existing = products.FirstOrDefault(p => p.SKU == Product.SKU);

            if (existing != null)
            {
                existing.Name = Product.Name;
                existing.Price = Product.Price;
                existing.Stock = Product.Stock;
                existing.ExpiryDate = Product.ExpiryDate;
            }

            return RedirectToPage("/Products/Stock");
        }
    }
}
