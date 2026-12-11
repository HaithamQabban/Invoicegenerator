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
}