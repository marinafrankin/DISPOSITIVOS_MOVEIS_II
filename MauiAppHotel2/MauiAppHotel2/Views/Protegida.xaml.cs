namespace MauiAppHotel2.Views;

public partial class Protegida : ContentPage
{
	public Protegida()
	{
		InitializeComponent();

		Task.Run(async () =>
        {
            var usuario_logado = await SecureStorage.Default.GetAsync("usuario_logado");
			if (lbl_boasvindas != null)
            	lbl_boasvindas.Text = $"Bem-vindo, {usuario_logado}!";
        });
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        bool confirmacao = await DisplayAlert("Atenção!", "Deseja realmente sair?", "Sim", "Não");

        if (confirmacao)
        {
            await SecureStorage.Default.SetAsync("usuario_logado", string.Empty);
            App.Current.MainPage = new Login();
        }
    }
}

