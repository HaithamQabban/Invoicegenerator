using invoicegenerator.Fonts;
using Microsoft.Extensions.DependencyInjection;
using PdfSharp.Fonts;

namespace invoicegenerator
{
    public partial class App : Application
    {
        public App()
        {
            GlobalFontSettings.FontResolver = new LiberationSansFontResolver();
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}