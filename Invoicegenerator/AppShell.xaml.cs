namespace invoicegenerator
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("createinvoice", typeof(Pages.CreateInvoicePage));
        }
    }
}
