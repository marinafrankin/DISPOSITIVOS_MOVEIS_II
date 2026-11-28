using MauiAppHotel2.Models;
using System.Text.Json;

namespace MauiAppHotel2.Views;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

	private async void Button_Clicked(object sender, EventArgs e)
	{
		try 
		{
			var email = txt_email.Text?.Trim();
			var senha = txt_senha.Text;

			if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
			{
				await DisplayAlert("Erro", "Preencha email e senha.", "OK");
				return;
			}

			var lista = await SecureStorage.GetAsync("usuarios");
			List<Usuarios> usuarios = new();
			if (!string.IsNullOrEmpty(lista))
			{
				try
				{
					usuarios = JsonSerializer.Deserialize<List<Usuarios>>(lista) ?? new List<Usuarios>();
				}
				catch
				{
					usuarios = new List<Usuarios>();
				}
			}

			var usuario = usuarios.FirstOrDefault(u => 
				string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase) && 
				u.Senha == senha);

			if (usuario != null)
            {
                await DisplayAlert("Sucesso", "Login realizado com sucesso!", "OK");
                await SecureStorage.SetAsync("usuario_logado", usuario.Email);
                App.Current.MainPage = new AppShell();
            }
            else
			{
                await DisplayAlert("Erro", "Email ou senha incorretos.", "OK");
			}
		}
        catch (Exception ex)
        {
            await DisplayAlert("Erro", ex.Message, "OK");
        }
    }

	private async void BtnIrParaCadastro_Clicked(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new Cadastro());
	}
}

