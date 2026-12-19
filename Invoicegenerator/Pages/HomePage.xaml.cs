using Microsoft.Maui.Storage;
using PdfSharp.Drawing;
using PdfSharp.Pdf;


namespace invoicegenerator.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OpenDetailsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("details");
    }
    private async void GenerateClicked(object sender, EventArgs e)
    {
        var document = new PdfDocument();
        document.Info.Title = "my first pdf";
        var page = document.AddPage();
        

        using (var graphics = XGraphics.FromPdfPage(page))
        {
            var font = new XFont("Open Sans", 20, XFontStyleEx.Regular);

            graphics.DrawString(
                "My first invoice PDF",
                font,
                XBrushes.Black,
                new XPoint(40, 60));
        }

        var folder = Path.Combine(FileSystem.AppDataDirectory, "Invoices");

        Directory.CreateDirectory(folder);

        var fileName = $"Invoice_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

        // 3. Save the PDF in this app's local data folder.
        var filePath = Path.Combine(folder, fileName);

        document.Save(filePath);

        await DisplayAlertAsync("PDF created", $"Saved to:\n{filePath}", "OK");
        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "PDF teilen",
            File = new ShareFile(filePath)
        });

    }
}
