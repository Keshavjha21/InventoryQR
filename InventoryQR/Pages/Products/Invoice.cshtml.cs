using InventoryQR.Models;
using InventoryQR.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryQR.Pages.Products
{
    public class InvoiceModel : PageModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerNumber { get; set; } = string.Empty;
        public List<CartItem> Cart { get; set; } = new List<CartItem>();
        public decimal Total { get; set; }

        public void OnGet(string id)
        {
            var invoice = FakeInvoiceService.GetInvoices().FirstOrDefault(i => i.Id == id);
            if (invoice != null)
            {
                CustomerName = invoice.CustomerName;
                CustomerNumber = invoice.CustomerNumber;
                Cart = invoice.Items;
                Total = invoice.Total;
            }
        }
    }
}
