namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnIniciarClicked(object sender, EventArgs e)
        {
            var operacoesEscolhidas = new List<string>();
            if (cbAdicao.IsChecked) operacoesEscolhidas.Add("+");
            if (cbSubtracao.IsChecked) operacoesEscolhidas.Add("-");
            if (cbMultiplicacao.IsChecked) operacoesEscolhidas.Add("*");
            if (cbDivisao.IsChecked) operacoesEscolhidas.Add("/");

            if (operacoesEscolhidas.Count == 0)
            {
                lbMensagem.Text = "Selecione pelo menos uma operação para jogar.";
                lbMensagem.IsVisible = true;
                return;
            }

            lbMensagem.IsVisible = false;

            GameSettings.OperacoesSelecionadas = operacoesEscolhidas;
            GameSettings.DificuldadeSelecionada = rbFacil.IsChecked
                ? Dificuldade.Facil
                : rbMedio.IsChecked
                    ? Dificuldade.Medio
                    : Dificuldade.Dificil;

            await Shell.Current.GoToAsync(nameof(GamePage));
        }
    }
}
