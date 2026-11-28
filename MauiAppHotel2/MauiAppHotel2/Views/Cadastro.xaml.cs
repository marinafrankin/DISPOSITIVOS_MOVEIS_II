using MauiAppHotel2.Models;

namespace MauiAppHotel2.Views;

public partial class Cadastro : ContentPage
{
	public Cadastro()
	{
		InitializeComponent();
	}

	private async void BtnCadastrar_Clicked(object sender, EventArgs e)
	{
		try
		{
			var usuario = new Usuarios
			{
				Nome = txt_nome.Text,
				Email = txt_email.Text,
				Senha = txt_senha.Text
			};

			var lista = await SecureStorage.GetAsync("usuarios") ?? string.Empty;
			var usuarios = string.IsNullOrEmpty(lista) 
				? new List<Usuarios>() 
				: System.Text.Json.JsonSerializer.Deserialize<List<Usuarios>>(lista) ?? new List<Usuarios>();

			if (usuarios.Any(u => u.Email == usuario.Email))
			{
				await DisplayAlert("Erro", "Email já cadastrado.", "OK");
				return;
			}

			usuarios.Add(usuario);
			var json = System.Text.Json.JsonSerializer.Serialize(usuarios);
			await SecureStorage.SetAsync("usuarios", json);

			await DisplayAlert("Sucesso", "Cadastro realizado com sucesso!", "OK");
			await Navigation.PopAsync();
		}
		catch (Exception ex)
		{
			await DisplayAlert("Erro", ex.Message, "OK");
		}
	}

	private async void BtnIrParaLogin_Clicked(object sender, EventArgs e)
	{
		await Navigation.PopAsync();
	}
}

