using Microsoft.Maui.Storage;
using PdfSharp.Drawing;
using PdfSharp.Pdf;


namespace invoicegenerator.Pages;

public partial class HomePage : ContentPage
{
    string title = "Rechnung";
    int total = 200;
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OpenCreateInvoiceClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createinvoice");
    }

}
