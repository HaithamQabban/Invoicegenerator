
using MigraDocCore.DocumentObjectModel;
using MigraDocCore.Rendering;

namespace invoicegenerator.Services;

public class InvoicePdfGenerator
{
    public string CreatePdf()
    {
        // Create document
        var document = new Document();

        // Create section (page)
        var section = document.AddSection();

        // Add title
        var title = section.AddParagraph("My First Invoice PDF");
        title.Format.Font.Size = 24;
        title.Format.Font.Bold = true;
        title.Format.SpaceAfter = Unit.FromPoint(20);

        // Add text
        section.AddParagraph("Hello from .NET MAUI!");
        section.AddParagraph("This PDF was generated locally.");

        // Add date
        section.AddParagraph(
            $"Date: {DateTime.Now:dd.MM.yyyy}");

        // Render PDF
        var renderer = new PdfDocumentRenderer(true)
        {
            Document = document
        };

        renderer.RenderDocument();

        // Save PDF
        string filePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "MyFirstPDF.pdf");

        renderer.PdfDocument.Save(filePath);

        return filePath;
    }
}
