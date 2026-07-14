using GestorGastosMobile.Data;
using GestorGastosMobile.Models;
using System.Globalization;

namespace GestorGastosMobile.Views
{
    public partial class ResumenPage : ContentPage
    {
        private readonly GastoDatabase _database;
        private bool _cargando = true;

        public ResumenPage(GastoDatabase database)
        {
            InitializeComponent();

            _database = database;

            CargarAnios();
            SeleccionarPeriodoActual();

            _cargando = false;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CargarResumen();
        }

        private void CargarAnios()
        {
            int anioActual = DateTime.Now.Year;

            AnioPicker.Items.Clear();

            for (int anio = anioActual - 5; anio <= anioActual + 1; anio++)
            {
                AnioPicker.Items.Add(anio.ToString());
            }
        }

        private void SeleccionarPeriodoActual()
        {
            int mesActual = DateTime.Now.Month;
            int anioActual = DateTime.Now.Year;

            MesPicker.SelectedIndex = mesActual - 1;

            string anioTexto = anioActual.ToString();
            int indexAnio = AnioPicker.Items.IndexOf(anioTexto);

            if (indexAnio >= 0)
            {
                AnioPicker.SelectedIndex = indexAnio;
            }
        }

        private async void OnPeriodoChanged(object sender, EventArgs e)
        {
            if (_cargando)
                return;

            await CargarResumen();
        }

        private async void OnActualizarClicked(object sender, EventArgs e)
        {
            await CargarResumen();
        }

        private async Task CargarResumen()
        {
            if (MesPicker.SelectedIndex < 0 || AnioPicker.SelectedIndex < 0)
                return;

            int mes = MesPicker.SelectedIndex + 1;

            if (!int.TryParse(AnioPicker.SelectedItem?.ToString(), out int anio))
                return;

            var gastosDelMes = await _database.ObtenerGastosPorMesAsync(mes, anio);

            decimal totalMes = gastosDelMes.Sum(g => g.Valor);
            int cantidadGastos = gastosDelMes.Count;

            var categoriaTop = gastosDelMes
                .GroupBy(g => g.Categoria)
                .Select(grupo => new
                {
                    Categoria = grupo.Key,
                    Total = grupo.Sum(g => g.Valor)
                })
                .OrderByDescending(x => x.Total)
                .FirstOrDefault();

            string nombreMes = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(mes);
            nombreMes = char.ToUpper(nombreMes[0]) + nombreMes.Substring(1);

            PeriodoLabel.Text = $"{nombreMes} {anio}";
            TotalMesLabel.Text = totalMes.ToString("C0");
            CantidadGastosLabel.Text = cantidadGastos.ToString();
            CategoriaTopLabel.Text = categoriaTop?.Categoria ?? "N/A";

            var resumenCategorias = gastosDelMes
                .GroupBy(g => g.Categoria)
                .Select(grupo =>
                {
                    decimal totalCategoria = grupo.Sum(g => g.Valor);
                    decimal porcentaje = totalMes > 0 ? (totalCategoria / totalMes) * 100 : 0;

                    return new ResumenCategoriaItem
                    {
                        Categoria = grupo.Key,
                        Total = totalCategoria,
                        Cantidad = grupo.Count(),
                        Porcentaje = porcentaje
                    };
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            CategoriasCollectionView.ItemsSource = resumenCategorias;
            GastosMesCollectionView.ItemsSource = gastosDelMes;
        }
    }

    public class ResumenCategoriaItem
    {
        public string Categoria { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public int Cantidad { get; set; }

        public decimal Porcentaje { get; set; }

        public string TotalTexto => Total.ToString("C0");

        public string CantidadTexto => $"{Cantidad} gasto(s)";

        public string PorcentajeTexto => $"{Porcentaje:N1}%";
    }
}