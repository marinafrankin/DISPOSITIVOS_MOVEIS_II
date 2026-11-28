using MauiAppLogin.Models;

namespace MauiAppLogin.Views;

public partial class Login : ContentPage
{
    List<Usuario> arr_usuarios = new()
    {
        new Usuario { Nome = "Marina", Email = "marina@gmail.com", Senha = "145" },
        new Usuario { Nome = "Speedblue", Email = "speedBlue.com", Senha = "123" },
        new Usuario { Nome = "Master", Email = "master@tora.com", Senha = "456" }
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Usuario dados_digitados = new()
            {
                Email = txt_email.Text,
                Senha = txt_senha.Text
            };

            bool encontrou = arr_usuarios.Any(i =>
            (i.Email == dados_digitados.Email && i.Senha == dados_digitados.Senha));

            if(encontrou)
            { 
                // await DisplayAlertAsync("Oba!", "Entrou", "OK");

                // Fazendo a persistência do "token" do Uasuário no SevureStorage
                await SecureStorage.SetAsync("usuario_logado", dados_digitados.Email);
                

                App.Current.MainPage = new Protegida();
            }
            else
                await DisplayAlertAsync("Erro", "Usuário ou senha inválidos.", "OK");

        }
        catch(Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }
    
}