
using invoicegenerator.Services;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;

namespace invoicegenerator.Pages;

public partial class CreateInvoicePage : ContentPage
{
    public CreateInvoicePage()
    {
        InitializeComponent();
    }

    private async void BackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnGeneratePdfClicked(object sender, EventArgs e)
    {
        try
        {
            var pdfGenerator = new InvoicePdfGenerator();
            var filePath = pdfGenerator.CreatePdf();
            Console.WriteLine($"PDF generated at: {filePath}");
            await DisplayAlertAsync("PDF created", $"Saved to:\n{filePath}", "OK");
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "PDF teilen",
                File = new ShareFile(filePath)
            });

        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                ex.Message,
                "OK");
        }
    }
}
