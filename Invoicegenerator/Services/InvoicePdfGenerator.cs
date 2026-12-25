using System.Globalization;
using Codecrete.SwissQRBill.Generator;
using Microsoft.Maui.Storage;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace invoicegenerator.Services;

public class InvoicePdfGenerator
{
    // The QR bill takes the bottom 105 mm of the A4 page (297 - 105 = 192 mm)
    private const double QrBillTopMm = 192;
    private const string AccountHolder = "QABBAN SABRI SALAH AHMED";
    private const string Iban = "CH9609000000145720936";
    private const string InvoiceReference = "SQ-2026-1224-001";

    public string CreatePdf()
    {
        var items = new[]
        {
            (Description: "White Basic Tank Top", Qty: 2, Price: 80m),
            (Description: "Denim Jacket",         Qty: 1, Price: 320m),
            (Description: "Bamboo Underwear",     Qty: 3, Price: 50m),
            (Description: "Striped Pants",        Qty: 1, Price: 240m),
        };

        decimal total = items.Sum(i => i.Qty * i.Price);

        // ---------- QR bill: build, validate, generate ----------
        Bill bill = CreateBill(total);
        byte[] qrBillPdf = GenerateQrBillPdf(bill);

        using var qrStream = new MemoryStream(qrBillPdf);
        using var qrForm = XPdfForm.FromStream(qrStream);

        // ---------- Invoice document ----------
        using var document = new PdfDocument();
        document.Info.Title = "Invoice";

        var page = document.AddPage();
        page.Size = PageSize.A4;   // 210 × 297 mm

        using (var g = XGraphics.FromPdfPage(page))
        {
            var titleFont = new XFont("Liberation Sans", 32, XFontStyleEx.Regular);
            var boldFont  = new XFont("Liberation Sans", 10, XFontStyleEx.Bold);
            var bodyFont  = new XFont("Liberation Sans", 10, XFontStyleEx.Regular);
            var totalFont = new XFont("Liberation Sans", 13, XFontStyleEx.Bold);

            const double margin = 40;
            double contentWidth = page.Width.Point - 2 * margin;
            double contentRight = page.Width.Point - margin;
            double quantityX = margin + contentWidth * 0.38;
            const double quantityWidth = 70;
            double unitPriceX = quantityX + quantityWidth;
            const double unitPriceWidth = 100;
            double totalX = unitPriceX + unitPriceWidth;
            double totalWidth = contentRight - totalX;

            // Header
            g.DrawString("Invoice", titleFont, XBrushes.Black,
                new XRect(margin, 30, contentWidth, 50), XStringFormats.TopRight);

            g.DrawString($"Account holder: {AccountHolder}", bodyFont, XBrushes.Black,
                new XPoint(margin, 88));
            g.DrawString("IBAN: CH96 0900 0000 1457 2093 6", bodyFont, XBrushes.Black,
                new XPoint(margin, 106));

            // Billed to
            g.DrawString("Billed to:", boldFont, XBrushes.Black, new XPoint(margin, 125));
            g.DrawString("Estelle Darcy", bodyFont, XBrushes.Black, new XPoint(margin, 143));
            g.DrawString("+123-456-7890", bodyFont, XBrushes.Black, new XPoint(margin, 161));
            g.DrawString("123 Anywhere St., Any City, ST 12345", bodyFont, XBrushes.Black, new XPoint(margin, 179));

            // Invoice meta
            string date = $"{DateTime.Now:dd.MM.yyyy}";
            g.DrawString($"Invoice No. {InvoiceReference}", bodyFont, XBrushes.Black,
                new XRect(margin, 125, contentWidth, 16), XStringFormats.TopRight);
            g.DrawString(date, bodyFont, XBrushes.Black,
                new XRect(margin, 143, contentWidth, 16), XStringFormats.TopRight);

            // Table header
            double y = 250;
            g.DrawString("Item", boldFont, XBrushes.Black,
                new XRect(margin, y, quantityX - margin, 16), XStringFormats.TopLeft);
            g.DrawString("Quantity", boldFont, XBrushes.Black,
                new XRect(quantityX, y, quantityWidth, 16), XStringFormats.TopCenter);
            g.DrawString("Unit Price", boldFont, XBrushes.Black,
                new XRect(unitPriceX, y, unitPriceWidth, 16), XStringFormats.TopRight);
            g.DrawString("Total", boldFont, XBrushes.Black,
                new XRect(totalX, y, totalWidth, 16), XStringFormats.TopRight);
            g.DrawLine(XPens.Black, margin, y + 20, contentRight, y + 20);

            // Table rows
            y = 285;
            foreach (var item in items)
            {
                g.DrawString(item.Description, bodyFont, XBrushes.Black,
                    new XRect(margin, y, quantityX - margin, 16), XStringFormats.TopLeft);
                g.DrawString(item.Qty.ToString(CultureInfo.InvariantCulture), bodyFont, XBrushes.Black,
                    new XRect(quantityX, y, quantityWidth, 16), XStringFormats.TopCenter);
                g.DrawString(Money(item.Price), bodyFont, XBrushes.Black,
                    new XRect(unitPriceX, y, unitPriceWidth, 16), XStringFormats.TopRight);
                g.DrawString(Money(item.Qty * item.Price), bodyFont, XBrushes.Black,
                    new XRect(totalX, y, totalWidth, 16), XStringFormats.TopRight);
                g.DrawLine(XPens.Gray, margin, y + 24, contentRight, y + 24);
                y += 40;
            }

            // Total bar
            double barY = y + 10;
            const double barWidth = 242;
            const double barHeight = 36;
            double barX = contentRight - barWidth;

            // Make sure the invoice content does not run into the QR bill area
            if (barY + barHeight > Mm(QrBillTopMm))
                throw new InvalidOperationException(
                    "Too many items: the invoice content overlaps the QR bill area.");

            g.DrawRectangle(XBrushes.Black, barX, barY, barWidth, barHeight);
            g.DrawString("Total", totalFont, XBrushes.White,
                new XRect(barX + 16, barY + 8, 100, 20), XStringFormats.TopLeft);
            g.DrawString(Money(total), totalFont, XBrushes.White,
                new XRect(barX + 116, barY + 8, barWidth - 132, 20), XStringFormats.TopRight);

            // QR bill at the bottom of the page: x = 0, y = 192 mm, 210 × 105 mm
            g.DrawImage(qrForm, 0, Mm(QrBillTopMm), Mm(210), Mm(105));
        }   // page finished here

        // Save
        var folder = Path.Combine(FileSystem.AppDataDirectory, "Invoices");
        Directory.CreateDirectory(folder);

        var fileName = $"Invoice_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        var filePath = Path.Combine(folder, fileName);

        document.Save(filePath);
        return filePath;
    }

    // ---------- QR bill ----------

    private static Bill CreateBill(decimal amount)
    {
        return new Bill
        {
            // creditor data (who gets paid)
            Account = Iban,   // normal IBAN; use the unstructured message for the transfer reference
            Creditor = new Address
            {
                Name = AccountHolder,
                PostalCode = "8640",
                Town = "Rapperswil",
                CountryCode = "CH"
            },

            // payment data
            Amount = amount,      // invoice total
            Currency = "CHF",

            // optional: who pays (shown on the slip)
            Debtor = new Address
            {
                Name = "Estelle Darcy",
                Street = "Dorfstrasse",
                HouseNo = "12",
                PostalCode = "3000",
                Town = "Bern",
                CountryCode = "CH"
            },

            // message to the creditor
            UnstructuredMessage = $"Invoice {InvoiceReference}",

            // format
            Format = new BillFormat
            {
                Language = Language.DE,
                SeparatorType = SeparatorType.DashedLineWithScissors,
                OutputSize = OutputSize.QrBillOnly,   // only the 210 × 105 mm slip
                GraphicsFormat = GraphicsFormat.PDF,
                FontFamily = "Liberation Sans"
            }
        };
    }

    private static byte[] GenerateQrBillPdf(Bill bill)
    {
        var result = QRBill.Validate(bill);
        if (!result.IsValid)
        {
            var errors = string.Join("\n", result.ValidationMessages
                .Select(m => $"{m.Field}: {m.MessageKey}"));
            throw new InvalidOperationException($"QR bill data is invalid:\n{errors}");
        }

        return QRBill.Generate(bill);
    }

    // Converts millimetres to PDFsharp points
    private static double Mm(double mm) => XUnit.FromMillimeter(mm).Point;

    private static string Money(decimal amount) =>
        "CHF " + amount.ToString("N2", CultureInfo.InvariantCulture);
}
