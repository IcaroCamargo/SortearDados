using RoladorDados.Models;

namespace RoladorDados
{
    public partial class MainPage : ContentPage
    {
        Random rnd = new Random();   

        public MainPage()
        {
            InitializeComponent();
        }

        private void SortearBtn_Clicked(object sender, EventArgs e)
        {
            /* if (Quantia.SelectedIndex >= 0)
             {
                 int lados = int.Parse(Quantia.SelectedItem.ToString());

                 int numero = rnd.Next(1, lados + 1);

                 Resultado.Text = numero.ToString();
             }*/

            int n = Convert.ToInt32(Quantia.SelectedItem);

           
                if (Quantia.SelectedIndex >= 0)
                {
                    Dado dado = new Dado(n);
                    dado.Rolar();
                    Resultado.Text = dado.LadoSorteado.ToString();
                }

                else 
                {  
               DisplayAlert("Erro", "Selecione os lados","OK"); 
                }
        }
    }

}
