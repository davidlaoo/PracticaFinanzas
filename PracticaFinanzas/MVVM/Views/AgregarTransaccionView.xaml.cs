using PracticaFinanzas.MVVM.Models;
using PracticaFinanzas.MVVM.ViewModels;

namespace PracticaFinanzas.MVVM.Views;

public partial class AgregarTransaccionView : ContentPage
{
    TransaccionViewModel vm;

	public AgregarTransaccionView(TransaccionViewModel viewmodel)
	{
		InitializeComponent();
        vm = viewmodel;
        BindingContext = vm;
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        if (vm.TransaccionActual != null)
        {
            if (vm.Transacciones.Contains(vm.TransaccionActual))
            {
                // actualizar
                TransaccionModel transaccion = vm.Transacciones.First(t => t.Identificador == vm.TransaccionActual.Identificador);
                transaccion.Nombre = vm.TransaccionActual.Nombre;
                transaccion.Cantidad = vm.TransaccionActual.Cantidad;
                transaccion.Fecha = vm.TransaccionActual.Fecha;
                transaccion.EsIngreso = vm.TransaccionActual.EsIngreso;
            } else
            {
                // agregar
                var nueva = new TransaccionModel(
                    vm.TransaccionActual.Nombre,
                    vm.TransaccionActual.Cantidad,
                    vm.TransaccionActual.Fecha,
                    vm.TransaccionActual.EsIngreso);

                nueva.Identificador = vm.Transacciones.Count + 1;

                vm.Transacciones.Add(nueva);
            }

            await vm.GuardarAsync();
        } else
        {
            await DisplayAlertAsync("Error","No se ha seleccionado nada. Como lo has hecho?","No se, dejame");
        }

        await Navigation.PopAsync();
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        // borrar
        if (vm.TransaccionActual != null)
        {
            TransaccionModel encontrada = vm.Transacciones.FirstOrDefault(t => t.Identificador == vm.TransaccionActual.Identificador, null);

            if (encontrada != null) {
                vm.Transacciones.Remove(encontrada);
                await vm.DeleteItemAsync(vm.TransaccionActual);
            } else
            {
                await DisplayAlertAsync("Error", "No puedes borrar un dato que no has creado", "Vale");
            }
        }

        await Navigation.PopAsync();
    }
}