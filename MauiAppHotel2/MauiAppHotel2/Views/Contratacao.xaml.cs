using MauiAppHotel2.Models;
using System.Collections.ObjectModel;

namespace MauiAppHotel2.Views;

public partial class Contratacao : ContentPage
{
	ObservableCollection<Quarto> lista_quartos = new()
	{
		new Quarto()
		{
			Descricao = "Suite Master",
			ValorDiariaAdulto = 200,
			ValorDiariaCrianca = 100
		},

        new Quarto()
        {
            Descricao = "Suite Premium",
            ValorDiariaAdulto = 170,
            ValorDiariaCrianca = 50
        },

        new Quarto()
        {
            Descricao = "Suite Plus",
            ValorDiariaAdulto = 100,
            ValorDiariaCrianca = 50
        },

        new Quarto()
        {
            Descricao = "Suite Comum",
            ValorDiariaAdulto = 90,
            ValorDiariaCrianca = 40
        }
    };

    public Contratacao()
    {
        InitializeComponent();

        pck_quarto.ItemsSource = lista_quartos;

        dtpck_checkin.MinimumDate = DateTime.Now;
    }

    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        dtpck_checkout.MinimumDate = dtpck_checkin.Date.Value.AddDays(1);
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Hospedagem h = new()
            {
                QtdAdultos = Convert.ToInt16(stp_adultos.Value),
                QtdCriancas = Convert.ToInt16(stp_criancas.Value),
                QuartoSelecionado = (Quarto)pck_quarto.SelectedItem,
                DataCheckIn = dtpck_checkin.Date,
                DataCheckOut = dtpck_checkout.Date
            };

            Navigation.PushAsync(new HospedagemContratada()
            {
                BindingContext = h
            });
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}