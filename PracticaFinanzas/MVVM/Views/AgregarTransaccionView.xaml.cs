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
            var nueva = new TransaccionModel(
                vm.TransaccionActual.Nombre,
                vm.TransaccionActual.Cantidad,
                vm.TransaccionActual.Fecha,
                vm.TransaccionActual.EsIngreso);

            vm.Transacciones.Add(nueva);
            vm.Transacciones = vm.Transacciones.ToList();
            await vm.GuardarAsync();
        } else
        {
            DisplayAlert("Error","No se ha seleccionado nada. Como lo has hecho?","No se, dejame");
        }

        await Navigation.PopAsync();
    }

    private async void Button_Clicked_1(object sender, EventArgs e)
    {
        // borrar
        if (vm.TransaccionActual != null)
        {
            vm.Transacciones.Remove(vm.TransaccionActual);
            vm.Transacciones = vm.Transacciones.ToList();
            await vm.GuardarAsync();
        }

        await Navigation.PopAsync();
    }
}