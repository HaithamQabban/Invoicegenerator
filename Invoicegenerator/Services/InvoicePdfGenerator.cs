
using Codecrete.SwissQRBill.Generator;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System.IO;
using Microsoft.Maui.Storage;

namespace invoicegenerator.Services;

public class InvoicePdfGenerator
{
    private static readonly Bill Bill = new Bill
    {
        // creditor data
        Account = "CH9600781622484102000",
        Creditor = new Address
        {
            Name = "Seemannschaft Rapperswil",
            PostalCode = "8640",
            Town = "Rapperswil",
            CountryCode = "CH"
        },

        // payment data
        Amount = null,
        Currency = "CHF",

        // more payment data
        UnstructuredMessage = "Ausflug Łódź",

        // format
        Format = new BillFormat
        {
            Language = Language.DE,
            SeparatorType = SeparatorType.DashedLineWithScissors,
            OutputSize = OutputSize.A4PortraitSheet,
            GraphicsFormat = GraphicsFormat.PDF,
            FontFamily = "Liberation Sans"
        }
    };

    public string CreatePdf(Stream inputPdfStream)
    {
        ArgumentNullException.ThrowIfNull(inputPdfStream);

        using var seekableInput = new MemoryStream();
        inputPdfStream.CopyTo(seekableInput);
        seekableInput.Position = 0;

        using var templateDoc = PdfReader.Open(seekableInput, PdfDocumentOpenMode.Import);
        if (templateDoc.Pages.Count == 0)
        {
            throw new InvalidDataException("The selected PDF does not contain any pages.");
        }

        using var doc = new PdfDocument();
        foreach (var page in templateDoc.Pages)
        {
            doc.AddPage(page);
        }

        var lastPage = doc.Pages[doc.Pages.Count - 1];
        using (var canvas = new PdfSharpCanvas(lastPage, "Liberation Sans"))
        {
            QRBill.Draw(Bill, canvas);
        }

        string outputPath = Path.Combine(FileSystem.AppDataDirectory, "Output2.pdf");
        doc.Save(outputPath);
        return outputPath;
    }
}

