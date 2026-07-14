using GestorGastosMobile.Views;

namespace GestorGastosMobile
{
    public partial class AppShell : Shell
    {
        public AppShell(
            DashboardPage dashboardPage,
            GastosPage gastosPage,
            ResumenPage resumenPage)
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(GastoFormPage), typeof(GastoFormPage));

            var tabBar = new TabBar();

            tabBar.Items.Add(new ShellContent
            {
                Title = "Inicio",
                Content = dashboardPage,
                Route = nameof(DashboardPage)
            });

            tabBar.Items.Add(new ShellContent
            {
                Title = "Gastos",
                Content = gastosPage,
                Route = nameof(GastosPage)
            });

            tabBar.Items.Add(new ShellContent
            {
                Title = "Resumen",
                Content = resumenPage,
                Route = nameof(ResumenPage)
            });

            Items.Add(tabBar);
        }
    }
}