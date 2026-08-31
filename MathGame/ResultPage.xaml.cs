namespace MathGame
{
    public partial class ResultPage : ContentPage
    {
        public ResultPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            int acertos = GameSettings.AcertosFinal;
            int erros = GameSettings.ErrosFinal;
            int total = acertos + erros;
            double percentual = total > 0 ? (double)acertos / total * 100 : 0;

            lbPontuacaoFinal.Text = $"Pontuação Final: {GameSettings.PontuacaoFinal} pontos";
            lbAcertosFinal.Text = $"Acertos: {acertos}";
            lbErrosFinal.Text = $"Erros: {erros}";
            lbPercentual.Text = $"Aproveitamento: {percentual:0.#}%";

            if (percentual >= 90)
            {
                lbClassificacao.Text = "Excelente!";
                lbClassificacao.TextColor = Colors.Green;
                imgResultado.Source = "win.png";
            }
            else if (percentual >= 70)
            {
                lbClassificacao.Text = "Muito Bom!";
                lbClassificacao.TextColor = Colors.DarkGreen;
                imgResultado.Source = "win.png";
            }
            else if (percentual >= 50)
            {
                lbClassificacao.Text = "Regular";
                lbClassificacao.TextColor = Colors.Orange;
                imgResultado.Source = "question.png";
            }
            else
            {
                lbClassificacao.Text = "Precisa Melhorar";
                lbClassificacao.TextColor = Colors.Red;
                imgResultado.Source = "loose.png";
            }
        }

        private async void OnJogarNovamenteClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
