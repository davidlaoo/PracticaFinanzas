using PracticaFinanzas.MVVM.ViewModels;

namespace PracticaFinanzas.MVVM.Views;

public partial class MainPage : ContentPage
{
	public MainPage(TransaccionViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new AgregarTransaccionView());
    }
}