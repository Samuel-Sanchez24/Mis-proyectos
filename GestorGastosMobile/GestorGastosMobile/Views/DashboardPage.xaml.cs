using GestorGastosMobile.Data;

namespace GestorGastosMobile.Views
{
    public partial class DashboardPage : ContentPage
    {
        private readonly GastoDatabase _database;

        public DashboardPage(GastoDatabase database)
        {
            InitializeComponent();
            _database = database;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CargarResumenMensual();
        }

        private async Task CargarResumenMensual()
        {
            var mesActual = DateTime.Now.Month;
            var anioActual = DateTime.Now.Year;

            var gastosDelMes = await _database.ObtenerGastosPorMesAsync(mesActual, anioActual);

            var totalMes = gastosDelMes.Sum(g => g.Valor);
            var cantidadGastos = gastosDelMes.Count;

            var categoriaTop = gastosDelMes
                .GroupBy(g => g.Categoria)
                .Select(grupo => new
                {
                    Categoria = grupo.Key,
                    Total = grupo.Sum(g => g.Valor)
                })
                .OrderByDescending(x => x.Total)
                .FirstOrDefault();

            TotalMesLabel.Text = totalMes.ToString("C0");
            CantidadGastosLabel.Text = cantidadGastos.ToString();
            CategoriaTopLabel.Text = categoriaTop?.Categoria ?? "N/A";
        }

        private async void OnRegistrarGastoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(GastoFormPage));
        }

        private async void OnResumenClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"//{nameof(ResumenPage)}");
        }

        private async void OnExplorarClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync($"//{nameof(GastosPage)}");
        }
    }
}