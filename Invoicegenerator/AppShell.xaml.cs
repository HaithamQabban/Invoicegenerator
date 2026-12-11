namespace invoicegenerator
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("details", typeof(Pages.DetailsPage));
        }
    }
}
