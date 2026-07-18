using Microsoft.AspNetCore.Mvc.RazorPages;
using InventoryQR.Models;
using InventoryQR.Services;
using QRCoder;

namespace InventoryQR.Pages.Products
{
    public class StockModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();
        public Dictionary<string, string> ProductQRCodes { get; set; } = new Dictionary<string, string>();

        public void OnGet()
        {
            Products = FakeProductService.Products;

            foreach (var p in Products)
            {
                var qrGenerator = new QRCodeGenerator();
                var qrCodeData = qrGenerator.CreateQrCode(p.SKU, QRCodeGenerator.ECCLevel.Q);
                var qrCode = new PngByteQRCode(qrCodeData);
                byte[] qrCodeAsPng = qrCode.GetGraphic(20);
                string qrBase64 = "data:image/png;base64," + Convert.ToBase64String(qrCodeAsPng);

                ProductQRCodes[p.SKU] = qrBase64;
            }
        }
    }
}
