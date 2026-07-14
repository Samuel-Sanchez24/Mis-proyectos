using GestorGastosMobile.Data;
using GestorGastosMobile.Models;
using System.Globalization;

namespace GestorGastosMobile.Views
{
    public partial class GastoFormPage : ContentPage, IQueryAttributable
    {
        private readonly GastoDatabase _database;
        private int _gastoId = 0;

        public GastoFormPage(GastoDatabase database)
        {
            InitializeComponent();

            _database = database;
            FechaPicker.Date = DateTime.Now;
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.ContainsKey("gastoId"))
            {
                string idTexto = query["gastoId"]?.ToString() ?? "0";

                if (int.TryParse(idTexto, out int id))
                {
                    _gastoId = id;
                    await CargarGastoParaEditar(id);
                }
            }
        }

        private async Task CargarGastoParaEditar(int id)
        {
            var gasto = await _database.ObtenerGastoPorIdAsync(id);

            if (gasto == null)
            {
                await DisplayAlertAsync("Error", "No se encontró el gasto seleccionado.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            TituloLabel.Text = "Editar gasto";
            GuardarButton.Text = "Actualizar gasto";

            DescripcionEntry.Text = gasto.Descripcion;
            ValorEntry.Text = gasto.Valor.ToString(CultureInfo.CurrentCulture);
            FechaPicker.Date = gasto.Fecha;
            CategoriaPicker.SelectedItem = gasto.Categoria;
            NotaEditor.Text = gasto.Nota;
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DescripcionEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Debes ingresar una descripción.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ValorEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Debes ingresar un valor.", "OK");
                return;
            }

            if (!decimal.TryParse(ValorEntry.Text, out decimal valor))
            {
                await DisplayAlertAsync("Validación", "El valor ingresado no es válido.", "OK");
                return;
            }

            if (valor <= 0)
            {
                await DisplayAlertAsync("Validación", "El valor debe ser mayor que cero.", "OK");
                return;
            }

            if (CategoriaPicker.SelectedItem == null)
            {
                await DisplayAlertAsync("Validación", "Debes seleccionar una categoría.", "OK");
                return;
            }

            var gasto = new Gasto
            {
                Id = _gastoId,
                Descripcion = DescripcionEntry.Text.Trim(),
                Valor = valor,
                Fecha = FechaPicker.Date ?? DateTime.Now,
                Categoria = CategoriaPicker.SelectedItem.ToString() ?? "Otros",
                Nota = NotaEditor.Text?.Trim() ?? string.Empty
            };

            await _database.GuardarGastoAsync(gasto);

            string mensaje = _gastoId == 0
                ? "El gasto fue guardado correctamente."
                : "El gasto fue actualizado correctamente.";

            await DisplayAlertAsync("Correcto", mensaje, "OK");

            await Shell.Current.GoToAsync("..");
        }

        private async void OnVolverClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}