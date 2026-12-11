using PracticaFinanzas.MVVM.ViewModels;
using PracticaFinanzas.Repositories;

namespace PracticaFinanzas.MVVM.Views;

public partial class MainPage : ContentPage
{
    TransaccionViewModel vm;

	public MainPage(TransaccionViewModel viewmodel)
	{
		InitializeComponent();
        vm = viewmodel;
        BindingContext = vm;
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new AgregarTransaccionView(vm));
    }

    private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (vm.TransaccionActual.Nombre != null)
            Navigation.PushAsync(new AgregarTransaccionView(vm));
    }
}