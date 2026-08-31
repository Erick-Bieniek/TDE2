using Microsoft.Maui.Dispatching;

namespace MathGame
{
    public partial class GamePage : ContentPage
    {
        private const int TotalQuestoes = 10;
        private const int TempoPorQuestaoSegundos = 30;

        private int questaoAtual = 1;
        private int pontuacao = 0;
        private int acertos = 0;
        private int erros = 0;

        private int operando1;
        private int operando2;
        private string operadorAtual = "+";
        private double respostaCorreta;

        private int segundosRestantes;
        private IDispatcherTimer? timer;
        private bool processandoResposta;

        private readonly Random rand = new();

        public GamePage()
        {
            InitializeComponent();
            GerarNovaQuestao();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            timer?.Stop();
        }

        private void GerarNovaQuestao()
        {
            processandoResposta = false;
            entryResposta.Text = string.Empty;
            entryResposta.IsEnabled = true;
            btConfirmar.IsEnabled = true;
            painelFeedback.IsVisible = false;

            lbProgresso.Text = $"Questão {questaoAtual} de {TotalQuestoes}";
            pbProgresso.Progress = (double)(questaoAtual - 1) / TotalQuestoes;

            var operacoes = GameSettings.OperacoesSelecionadas;
            operadorAtual = operacoes[rand.Next(operacoes.Count)];

            var (min, max) = GameSettings.ObterFaixaValores();

            switch (operadorAtual)
            {
                case "+":
                    operando1 = rand.Next(min, max + 1);
                    operando2 = rand.Next(min, max + 1);
                    respostaCorreta = operando1 + operando2;
                    break;

                case "-":
                    operando1 = rand.Next(min, max + 1);
                    operando2 = rand.Next(min, max + 1);
                    if (operando2 > operando1)
                        (operando1, operando2) = (operando2, operando1);
                    respostaCorreta = operando1 - operando2;
                    break;

                case "*":
                    operando1 = rand.Next(min, max + 1);
                    operando2 = rand.Next(min, max + 1);
                    respostaCorreta = operando1 * operando2;
                    break;

                case "/":
                default:
                    {
                        operando2 = rand.Next(min, max + 1);       // divisor
                        int quociente = rand.Next(min, max + 1);   // resultado esperado
                        operando1 = operando2 * quociente;         // dividendo (garante divisão exata)
                        respostaCorreta = quociente;
                        break;
                    }
            }

            lbOperando1.Text = operando1.ToString();
            lbOperando2.Text = operando2.ToString();
            lbOperador.Text = operadorAtual switch
            {
                "*" => "×",
                "/" => "÷",
                _ => operadorAtual
            };

            IniciarTimer();
        }

        private void IniciarTimer()
        {
            timer?.Stop();
            segundosRestantes = TempoPorQuestaoSegundos;
            AtualizarTimerVisual();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            segundosRestantes--;
            AtualizarTimerVisual();

            if (segundosRestantes <= 0)
            {
                timer?.Stop();
                ProcessarResposta(esgotouTempo: true);
            }
        }

        private void AtualizarTimerVisual()
        {
            int segundosExibidos = Math.Max(segundosRestantes, 0);
            lbTempo.Text = $"{segundosExibidos}s";
            pbTempo.Progress = segundosExibidos / (double)TempoPorQuestaoSegundos;

            if (segundosRestantes <= 5)
                pbTempo.ProgressColor = Colors.Red;
            else if (segundosRestantes <= 15)
                pbTempo.ProgressColor = Colors.Orange;
            else
                pbTempo.ProgressColor = Colors.Green;
        }

        private void OnRespostaTextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NewTextValue))
                return;

            string filtrado = new string(e.NewTextValue.Where(char.IsDigit).ToArray());
            if (filtrado != e.NewTextValue)
                entryResposta.Text = filtrado;
        }

        private async void OnConfirmarClicked(object sender, EventArgs e)
        {
            if (processandoResposta)
                return;

            if (string.IsNullOrWhiteSpace(entryResposta.Text))
            {
                await DisplayAlert("Atenção", "Digite uma resposta antes de confirmar.", "OK");
                return;
            }

            timer?.Stop();
            ProcessarResposta(esgotouTempo: false);
        }

        private async void ProcessarResposta(bool esgotouTempo)
        {
            if (processandoResposta)
                return;
            processandoResposta = true;

            entryResposta.IsEnabled = false;
            btConfirmar.IsEnabled = false;

            bool acertou = false;

            if (!esgotouTempo && double.TryParse(entryResposta.Text, out double respostaUsuario))
            {
                acertou = Math.Abs(respostaUsuario - respostaCorreta) < 0.001;
            }

            if (acertou)
            {
                acertos++;
                int pontosBase = GameSettings.ObterPontosBase();
                int bonusVelocidade = Math.Max(segundosRestantes, 0);
                int pontosGanhos = pontosBase + bonusVelocidade;
                pontuacao += pontosGanhos;

                imgFeedback.Source = "win.png";
                lbFeedback.Text = $"Correto! +{pontosGanhos} pontos";
                lbFeedback.TextColor = Colors.Green;
            }
            else
            {
                erros++;
                imgFeedback.Source = "loose.png";
                lbFeedback.Text = esgotouTempo
                    ? $"Tempo esgotado! A resposta era {respostaCorreta:0.##}"
                    : $"Errado! A resposta era {respostaCorreta:0.##}";
                lbFeedback.TextColor = Colors.Red;
            }

            lbPontuacao.Text = $"Pontuação: {pontuacao}";
            lbAcertos.Text = $"Acertos: {acertos}";
            lbErros.Text = $"Erros: {erros}";
            painelFeedback.IsVisible = true;

            await Task.Delay(1500);

            questaoAtual++;

            if (questaoAtual > TotalQuestoes)
            {
                GameSettings.PontuacaoFinal = pontuacao;
                GameSettings.AcertosFinal = acertos;
                GameSettings.ErrosFinal = erros;
                await Shell.Current.GoToAsync(nameof(ResultPage));
            }
            else
            {
                GerarNovaQuestao();
            }
        }
    }
}
