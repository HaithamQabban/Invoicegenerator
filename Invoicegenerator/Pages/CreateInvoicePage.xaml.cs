
using invoicegenerator.Services;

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
            var service = new InvoicePdfGenerator();

            string filePath = service.CreatePdf();

            await DisplayAlert(
                "Success",
                $"PDF created successfully!\n\n{filePath}",
                "OK");

            // Open the native sharing menu
            await Share.Default.RequestAsync(
                new ShareFileRequest
                {
                    Title = "Share Invoice PDF",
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
