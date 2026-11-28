namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            double etanol = Convert.ToDouble(txt_etanol.Text);
            double gasolina = Convert.ToDouble(txt_gasolina.Text);
            string msg = "";

            if ((gasolina * 0.7) > etanol) 
            {
                msg = "Compensa a gasolina";
            }else
            {
                msg = "Compensa o etanol";
            }
            DisplayAlertAsync("Resultado", msg, "OK");
        }
    }
}
