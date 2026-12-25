namespace invoicegenerator.Pages;

public partial class FaqPage : ContentPage
{
	public FaqPage()
	{
		InitializeComponent();
	}
    private void OnDropdownClicked(object sender, EventArgs e)
    {
        DropdownContent.IsVisible = !DropdownContent.IsVisible;
    }
}
