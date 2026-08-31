namespace MathGame
{
    public enum Dificuldade
    {
        Facil,
        Medio,
        Dificil
    }

    /// <summary>
    /// Guarda a configuração escolhida pelo jogador (dificuldade e operações)
    /// e o resultado final da partida, para passar essas informações
    /// entre as páginas MainPage -> GamePage -> ResultPage.
    /// </summary>
    public static class GameSettings
    {
        public static Dificuldade DificuldadeSelecionada { get; set; } = Dificuldade.Facil;

        public static List<string> OperacoesSelecionadas { get; set; } = new() { "+", "-", "*", "/" };

        public static int PontuacaoFinal { get; set; }
        public static int AcertosFinal { get; set; }
        public static int ErrosFinal { get; set; }

        public static (int min, int max) ObterFaixaValores()
        {
            return DificuldadeSelecionada switch
            {
                Dificuldade.Facil => (1, 10),
                Dificuldade.Medio => (1, 50),
                Dificuldade.Dificil => (1, 100),
                _ => (1, 10)
            };
        }

        public static int ObterPontosBase()
        {
            return DificuldadeSelecionada switch
            {
                Dificuldade.Facil => 10,
                Dificuldade.Medio => 20,
                Dificuldade.Dificil => 30,
                _ => 10
            };
        }
    }
}
