using InventoryQR.Helpers;
using InventoryQR.Models;
using InventoryQR.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryQR.Pages.Products
{
    public class ScanModel : PageModel
    {
        [BindProperty]
        public string SKU { get; set; } = string.Empty;

        [BindProperty]
        public int Quantity { get; set; } = 1;

        [BindProperty]
        public Customer Customer { get; set; } = new Customer();

        public List<CartItem> Cart { get; set; } = new List<CartItem>();

        // Messages to display on page
        public string Message { get; set; } = string.Empty;
        public string MessageClass { get; set; } = "alert-info";

        public void OnGet()
        {
            Cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();
        }

        public IActionResult OnPostAdd()
        {
            Cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            var product = FakeProductService.Products.FirstOrDefault(p => p.SKU == SKU);
            if (product == null)
            {
                Message = $"❌ Product with SKU '{SKU}' not found!";
                MessageClass = "alert-danger";
                return Page();
            }

            // Already in cart?
            var cartItem = Cart.FirstOrDefault(c => c.Product.SKU == SKU);
            int currentInCart = cartItem?.Quantity ?? 0;

            int totalRequested = currentInCart + Quantity;

            if (totalRequested > product.Stock)
            {
                // Stock exceed → don't add, show message
                int available = product.Stock - currentInCart;
                Message = $"⚠ Out of stock! Available quantity: {available}";
                MessageClass = "alert-warning";
                return Page(); // exit without adding
            }

            // Safe to add
            if (cartItem != null)
                cartItem.Quantity += Quantity;
            else
                Cart.Add(new CartItem { Product = product, Quantity = Quantity });

            Message = $"✅ Added {Quantity} x {product.Name} to cart!";
            MessageClass = "alert-success";

            HttpContext.Session.SetObject("Cart", Cart);
            return Page();
        }


        public IActionResult OnPostConfirm()
        {
            Cart = HttpContext.Session.GetObject<List<CartItem>>("Cart") ?? new List<CartItem>();

            if (!Cart.Any())
            {
                Message = "⚠ Cart is empty!";
                MessageClass = "alert-warning";
                return Page();
            }

            // Reduce stock
            foreach (var item in Cart)
            {
                var product = FakeProductService.Products.FirstOrDefault(p => p.SKU == item.Product.SKU);
                if (product != null)
                    product.Stock -= item.Quantity;
            }

            // Save invoice
            var invoice = new Invoice
            {
                CustomerName = Customer.Name,
                CustomerNumber = Customer.Number,
                Date = DateTime.Now,
                Items = Cart.Select(c => new CartItem { Product = c.Product, Quantity = c.Quantity }).ToList(),
                Total = Cart.Sum(c => c.Product.Price * c.Quantity)
            };
            FakeInvoiceService.AddInvoice(invoice);

            HttpContext.Session.Remove("Cart"); // Clear cart

            // Pass index of last invoice to Invoice page
            TempData["InvoiceIndex"] = FakeInvoiceService.Invoices.Count - 1;
            return RedirectToPage("Invoice");
        }

    }
}
