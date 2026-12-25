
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
            var selectedPdf = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select an invoice PDF"
            });

            if (selectedPdf is null)
            {
                return;
            }

            var service = new InvoicePdfGenerator();
            using var inputPdf = await selectedPdf.OpenReadAsync();
            string filePath = service.CreatePdf(inputPdf);

            await DisplayAlert(
                "Success",
                $"PDF created successfully!\n\n{filePath}",
                "OK");

            // open the native sharing menu
            await Share.Default.RequestAsync(
                new ShareFileRequest
                {
                    Title = "Share invoice PDF",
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
