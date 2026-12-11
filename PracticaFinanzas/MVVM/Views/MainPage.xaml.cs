using Bogus;
using PracticaFinanzas.MVVM.Models;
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
        var transaccionFaker = new Faker<TransaccionModel>("es")
            .RuleFor(t => t.Nombre, f => f.Commerce.ProductName())
            .RuleFor(t => t.Cantidad, f => f.Random.Float(-5, 5))
            .RuleFor(t => t.EsIngreso, f => f.Random.Bool())
            .RuleFor(t => t.Fecha, f => f.Date.Soon(1));

        vm.TransaccionActual = transaccionFaker.Generate();
        Navigation.PushAsync(new AgregarTransaccionView(vm));
    }

    private void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (vm.TransaccionActual.Nombre != null)
            Navigation.PushAsync(new AgregarTransaccionView(vm));
    }
}