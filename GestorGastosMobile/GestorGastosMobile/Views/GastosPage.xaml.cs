using GestorGastosMobile.Data;

namespace GestorGastosMobile.Views
{
    public partial class GastosPage : ContentPage
    {
        private readonly GastoDatabase _database;

        public GastosPage(GastoDatabase database)
        {
            InitializeComponent();

            _database = database;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await CargarGastos();
        }

        private async Task CargarGastos()
        {
            var gastos = await _database.ObtenerGastosAsync();
            GastosCollectionView.ItemsSource = gastos;
        }

        private async void OnNuevoGastoClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(GastoFormPage));
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                await Shell.Current.GoToAsync($"{nameof(GastoFormPage)}?gastoId={id}");
            }
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                bool confirmar = await DisplayAlertAsync(
                    "Eliminar gasto",
                    "¿Seguro que deseas eliminar este gasto?",
                    "Sí, eliminar",
                    "Cancelar");

                if (!confirmar)
                    return;

                var gasto = await _database.ObtenerGastoPorIdAsync(id);

                if (gasto == null)
                {
                    await DisplayAlertAsync("Error", "No se encontró el gasto.", "OK");
                    return;
                }

                await _database.EliminarGastoAsync(gasto);

                await DisplayAlertAsync("Correcto", "El gasto fue eliminado.", "OK");

                await CargarGastos();
            }
        }
    }
}