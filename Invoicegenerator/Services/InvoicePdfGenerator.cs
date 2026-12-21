
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Codecrete.SwissQRBill.Generator;

namespace invoicegenerator.Services;

public class InvoicePdfGenerator
{
    public string CreatePdf()
    {
        // 1. Create Swiss QR bill
        var bill = new Bill
        {
            Account = "CH370020620672593240E",


            Creditor = new Address
            {
                Name = "Your business name",
                Street = "Your street",
                HouseNo = "1",
                PostalCode = "8000",
                Town = "Zurich",
                CountryCode = "CH"
            },

            Amount = 25.50m,
            Currency = "CHF",

            Debtor = new Address
            {
                Name = "Customer name",
                Street = "Customer street",
                HouseNo = "1",
                PostalCode = "3000",
                Town = "Bern",
                CountryCode = "CH"
            },

            UnstructuredMessage = "Invoice 123",

            Format = new BillFormat
            {
                Language = Language.EN,
                SeparatorType = SeparatorType.DashedLineWithScissors,

                // QR bill automatically appears at bottom of A4
                OutputSize = OutputSize.A4PortraitSheet,

                GraphicsFormat = GraphicsFormat.PDF
            }
        };

        // 2. Generate complete A4 PDF containing QR bill
        byte[] qrPdf = QRBill.Generate(bill);

        // 3. Open generated PDF with PDFsharp
        var folder = Path.Combine(
            FileSystem.AppDataDirectory,
            "Invoices");

        Directory.CreateDirectory(folder);

        var fileName =
            $"Invoice_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

        var filePath = Path.Combine(folder, fileName);

        using (var stream = new MemoryStream(qrPdf))
        using (var document = PdfReader.Open(
            stream,
            PdfDocumentOpenMode.Modify))
        {
            // Get existing A4 page
            var page = document.Pages[0];

            // 4. Draw invoice content on TOP of the page
            using (var graphics = XGraphics.FromPdfPage(
                page,
                XGraphicsPdfPageOptions.Append))
            {
                var titleFont = new XFont(
                    "Open Sans",
                    20,
                    XFontStyleEx.Bold);

                var normalFont = new XFont(
                    "Open Sans",
                    11,
                    XFontStyleEx.Regular);

                var boldFont = new XFont(
                    "Open Sans",
                    11,
                    XFontStyleEx.Bold);

                double left = 40;
                double y = 50;

                // Invoice title
                graphics.DrawString(
                    "INVOICE",
                    titleFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                y += 40;

                // Invoice number
                graphics.DrawString(
                    "Invoice number: INV-123",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                y += 20;

                // Invoice date
                graphics.DrawString(
                    $"Date: {DateTime.Now:dd.MM.yyyy}",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                y += 40;

                // Customer information
                graphics.DrawString(
                    "Bill to:",
                    boldFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                y += 20;

                graphics.DrawString(
                    "Customer name",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                y += 20;

                graphics.DrawString(
                    "Customer street, 3000 Bern",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                y += 50;

                // Invoice description
                graphics.DrawString(
                    "Description",
                    boldFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                graphics.DrawString(
                    "Amount",
                    boldFont,
                    XBrushes.Black,
                    new XPoint(450, y));

                y += 25;

                graphics.DrawLine(
                    XPens.Black,
                    left,
                    y,
                    page.Width.Point - left,
                    y);

                y += 25;

                graphics.DrawString(
                    "Services",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(left, y));

                graphics.DrawString(
                    "25.50 CHF",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(450, y));

                y += 40;

                // Total
                graphics.DrawLine(
                    XPens.Black,
                    left,
                    y,
                    page.Width.Point - left,
                    y);

                y += 25;

                graphics.DrawString(
                    "TOTAL: 25.50 CHF",
                    boldFont,
                    XBrushes.Black,
                    new XPoint(left, y));
            }

            // 5. Save combined PDF
            document.Save(filePath);
        }

        return filePath;
    }
}
