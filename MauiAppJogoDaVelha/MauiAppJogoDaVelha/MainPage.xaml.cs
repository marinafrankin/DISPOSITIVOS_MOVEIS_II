namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button botao_pressionado = (Button)sender;

            botao_pressionado.IsEnabled = false;

            if (vez == "X")
            {
                botao_pressionado.Text = "X";
                vez = "O";
            }
            else
            {
                botao_pressionado.Text = "O";
                vez = "X";
            }

            if(btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
            {
                DisplayAlert("Parabéns", "O X ganhou !", " :) ");
                zerar();
            }

            if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X")
            {
                DisplayAlert("Parabéns", "O X ganhou !", " :) ");
                zerar();
            }

            if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Parabéns", "O X ganhou !", " :) ");
                zerar();
            }
        }
        void zerar()
        {
            btn12.Text = "";
            btn10.IsEnabled = true;
            btn11.IsEnabled = true;

            btn22.Text = "";
            btn20.IsEnabled = true;
            btn21.IsEnabled = true;

            btn32.Text = "";
            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
        }
    }
}
