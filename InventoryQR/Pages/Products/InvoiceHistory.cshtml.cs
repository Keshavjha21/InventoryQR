using InventoryQR.Models;
using InventoryQR.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace InventoryQR.Pages.Products
{
    public class InvoiceHistoryModel : PageModel
    {
        public List<Invoice> Invoices { get; set; } = new List<Invoice>();

        public void OnGet()
        {
            Invoices = FakeInvoiceService.GetInvoices();
        }
    }
}
