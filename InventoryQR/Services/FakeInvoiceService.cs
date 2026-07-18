using InventoryQR.Models;
using System.Collections.Generic;

namespace InventoryQR.Services
{
    public static class FakeInvoiceService
    {
        public static List<Invoice> Invoices { get; set; } = new List<Invoice>();

        public static void AddInvoice(Invoice invoice)
        {
            Invoices.Add(invoice);
        }

        public static List<Invoice> GetInvoices()
        {
            return Invoices;
        }
    }
}
