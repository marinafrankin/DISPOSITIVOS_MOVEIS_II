using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProdutos : ContentPage
{
    ObservableCollection<Produto> lista_produtos = new();

    public ListaProdutos()
	{
		InitializeComponent();
        lst_produtos.ItemsSource = lista_produtos;
    }

    protected async override void OnAppearing()
    {
        try
        {
            lista_produtos.Clear();
            List<Produto> tmp = await App.Db.Select();
            tmp.ForEach(i => lista_produtos.Add(i));
        
        } catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private void ToolbarItem_Clicked_Somar(object sender, EventArgs e)
    {
        double soma = lista_produtos.Sum(i => i.Total);
        string msg = $"O total é {soma:C}";
        DisplayAlertAsync("Total", msg, "OK");
    }

    private void ToolbarItem_Clicked_Adicionar(object sender, EventArgs e)
    {
        Navigation.PushAsync(new NovoProduto());
    }

    private async void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {
        try
        {
            string q = e.NewTextValue;
            lst_produtos.IsRefreshing = true;
            lista_produtos.Clear();
            List<Produto> tmp = await App.Db.Search(q);
            tmp.ForEach(i => lista_produtos.Add(i));

        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }finally
        {
            lst_produtos.IsRefreshing = false;
        }
    }

    private void lst_produtos_Refreshing(object sender, EventArgs e)
    {

    }

    private async Task lst_produtos_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        try
        {
            Produto? p = e.SelectedItem as Produto;

            await Navigation.PushAsync(new EditarProduto
            {
                BindingContext = p,
            });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    private async void MenuItem_Clicked(object sender, EventArgs e)
    {
        try
        {
            MenuItem? selecionado = sender as MenuItem;
            Produto? p = selecionado?.BindingContext as Produto;

            bool confirmacao = await DisplayAlertAsync(
                "Tem certeza?",
                $"Remover {p.Descricao} no valor de {p.Total:C}?",
                "Sim", "Não");

            if (confirmacao)
            {
                await App.Db.Delete(p.Id);
                lista_produtos.Remove(p);
            }

        } catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    private void ToolbarItem_Clicked_2(object sender, EventArgs e)
    {

    }
}