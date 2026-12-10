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

    private void Button_Clicked(object sender, EventArgs e)
    {
        // guardar
        if (vm.TransaccionActual != null)
            vm.Transacciones.Add(new TransaccionModel(vm.TransaccionActual.Nombre, vm.TransaccionActual.Cantidad, vm.TransaccionActual.Fecha, vm.TransaccionActual.EsIngreso));
            Navigation.PopAsync();
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {
        // borrar
        if (vm.TransaccionActual != null)
            vm.Transacciones.Remove(vm.TransaccionActual);

        Navigation.PopAsync();
    }
}