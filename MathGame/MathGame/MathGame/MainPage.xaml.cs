
using System.Collections;

namespace MathGame
{


    public partial class MainPage : ContentPage
    {


        public enum Dificuldade { Facil, Medio, Dificil}

        Dificuldade dificuldadeAtual = Dificuldade.Facil;
        
        const int TotalQuestoes = 10;
        int iQuestaoAtual = 0;
        int iPontuacaoTotal = 0;

        bool bSomaHabilitada = true;
        bool bSubtracaoHabilitada = true;
        bool bMultiplicacaoHabilitada = true;
        bool bDivisaoHabilitada = true;

        int iLB1 = 0;
        int iLB3 = 0;

        float fR = 0.0f;

        int iAcertouCount = 0;
        int iErrouCount = 0;

        System.Random rand = new System.Random();

        const int TEMPO_QUESTAO_SEGUNDOS = 30;
        IDispatcherTimer? timerQuestao;
        int iTempoRestante = TEMPO_QUESTAO_SEGUNDOS;
        bool bProcessandoResposta = false;
        
        public MainPage()
        {
            InitializeComponent();

            pkDificuldade.ItemsSource = new List<string> { "Fácil", "Médio", "Difícil" };
            pkDificuldade.SelectedIndex = 0;

            timerQuestao = Dispatcher.CreateTimer();
            timerQuestao.Interval = TimeSpan.FromSeconds(1);
            timerQuestao.Tick += TimerQuestao_Tick;

            GerarJogo();
        }

        private void pkDificuldade_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (pkDificuldade.SelectedIndex)
            {
                case 0: dificuldadeAtual = Dificuldade.Facil; break;
                case 1: dificuldadeAtual = Dificuldade.Medio; break;
                case 2: dificuldadeAtual = Dificuldade.Dificil; break;
            }
        }

        private void cbOperacao_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            bSomaHabilitada = cbSoma.IsChecked;
            bSubtracaoHabilitada = cbSubtracao.IsChecked;
            bMultiplicacaoHabilitada = cbMultiplicacao.IsChecked;
            bDivisaoHabilitada = cbDivisao.IsChecked;
        }

        private void txR_TextChanged(object sender, TextChangedEventArgs e)
        {
            string textoNovo = e.NewTextValue;
            if (string.IsNullOrEmpty(textoNovo))
                return;

            string textoFiltrado = "";
            for (int i = 0; i < textoNovo.Length; i++)
            {
                char c = textoNovo[i];
                // Aceita dígitos, e o sinal "-" só se for o primeiro caractere
                if (char.IsDigit(c) || (c == '-' && i == 0))
                    textoFiltrado += c;
            }

            if (textoFiltrado != textoNovo)
                txR.Text = textoFiltrado;
        }

        private async void btOK_Clicked(object sender, EventArgs e)
        {
            if (bProcessandoResposta) return;

            float fResult = 0.0f;
            try
            {
                fResult = Convert.ToSingle(txR.Text);
            }
            catch (Exception ex)
            {
               await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            timerQuestao?.Stop();
            bProcessandoResposta = true;

            // Se o usuário acertou a resposta...
            if (fResult == fR)
            {
                iAcertouCount++;
                lbAcertou.Text = $"Acertos: {iAcertouCount}";
                imR.Source = "win.png";

                int pontosBase = ObterPontosBase();
                int bonusVelocidade = iTempoRestante * BONUS_POR_SEGUNDO;
                int pontosGanhos = pontosBase + bonusVelocidade;

                iPontuacaoTotal += pontosGanhos;
                lbPontuacao.Text = $"Pontos: {iPontuacaoTotal}";
            }

            // Se o usuário errou a resposta...
            else
            {
                iErrouCount++;
                lbErrou.Text = $"Erros: {iErrouCount}";
                imR.Source = "loose.png";
            }

            // Aguarda 2 segundos para o usuário visualizar o
            // resultado
            await Task.Delay(2000);
            imR.Source = "question.png";

            bProcessandoResposta = false;

            // Gera um novo jogo
            GerarJogo();
        }

        int ObterLimiteDificuldade ()
        {
            switch (dificuldadeAtual)
            {
                case Dificuldade.Facil: return 10;
                case Dificuldade.Medio: return 50;
                case Dificuldade.Dificil: return 100;
                default: return 0;
            }
        }

        const int BONUS_POR_SEGUNDO = 2;

        int ObterPontosBase()
        {
            switch (dificuldadeAtual)
            {
                case Dificuldade.Facil: return 10;
                case Dificuldade.Medio: return 20;
                case Dificuldade.Dificil: return 30;
                default: return 10;
            }
        }

        List<char> ObterOperacoesHabilitadas()
        {
            var lista = new List<char>();
            if (bSomaHabilitada) lista.Add('+');
            if (bSubtracaoHabilitada) lista.Add('-');
            if (bMultiplicacaoHabilitada) lista.Add('*');
            if (bDivisaoHabilitada) lista.Add('/');

            if (lista.Count == 0)
                lista.Add('+');

            return lista;
        }

        private async Task TempoEsgotadoAsync()
        {
            if (bProcessandoResposta)
                return;

            bProcessandoResposta = true;

            iErrouCount++;
            lbErrou.Text = $"Erros: {iErrouCount}";
            imR.Source = "loose.png";

            await Task.Delay(2000);
            imR.Source = "question.png";

            bProcessandoResposta = false;

            GerarJogo();
        }

        private void TimerQuestao_Tick(object? sender, EventArgs e)
        {
            iTempoRestante--;
            AtualizarVisualTimer();

            if (iTempoRestante <= 0)
            {
                timerQuestao?.Stop();
                _ = TempoEsgotadoAsync();
            }
        }

        private void AtualizarVisualTimer()
        {
            lbTimer.Text = $"{iTempoRestante}s";
            pbTimer.Progress = (double)iTempoRestante / TEMPO_QUESTAO_SEGUNDOS;

            if (iTempoRestante <= 5)
            {
                lbTimer.TextColor = Colors.Red;
                pbTimer.ProgressColor = Colors.Red;
            }
            else if (iTempoRestante <= 15)
            {
                lbTimer.TextColor = Colors.Orange;
                pbTimer.ProgressColor = Colors.Orange;
            }
            else
            {
                lbTimer.TextColor = Colors.Green;
                pbTimer.ProgressColor = Colors.Green;
            }
        }

        private void IniciarTimer()
        {
            iTempoRestante = TEMPO_QUESTAO_SEGUNDOS;
            AtualizarVisualTimer();
            timerQuestao?.Start();
        }

        private async Task FinalizarPartidaAsync()
        {
            timerQuestao?.Stop();

            string classificacao = ObterClassificacaoDesempenho();

            string mensagem = $"Você completou as {TotalQuestoes} questões!\n\n" +
                               $"Acertos: {iAcertouCount}\n" +
                               $"Erros: {iErrouCount}\n" +
                               $"Pontuação total: {iPontuacaoTotal}\n\n" +
                               $"Classificação: {classificacao}";

            await DisplayAlertAsync("Fim de jogo", mensagem, "Jogar novamente");

            ReiniciarPartida();
        }

        string ObterClassificacaoDesempenho()
        {
            double percentualAcertos = (double)iAcertouCount / TotalQuestoes;

            if (percentualAcertos >= 0.9) return "Excelente";
            if (percentualAcertos >= 0.7) return "Muito bom";
            if (percentualAcertos >= 0.5) return "Bom";
            return "Precisa praticar mais";
        }

        void ReiniciarPartida()
        {
            iQuestaoAtual = 0;
            iAcertouCount = 0;
            iErrouCount = 0;
            iPontuacaoTotal = 0;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontuacao.Text = "Pontos: 0";

            GerarJogo();
        }

        public void GerarJogo()
        {
            if (iQuestaoAtual >= TotalQuestoes)
            {
                _ = FinalizarPartidaAsync();
                return;
            }

            iQuestaoAtual++;
            lbProgresso.Text = $"Questão {iQuestaoAtual} de {TotalQuestoes}";
            pbProgresso.Progress = (double)iQuestaoAtual / TotalQuestoes;

            int iLimite = ObterLimiteDificuldade();
            iLB1 = rand.Next(1, iLimite + 1);
            iLB3 = rand.Next(1, iLimite + 1);

            var operacoesDisponiveis = ObterOperacoesHabilitadas();
            char cOperacao = operacoesDisponiveis[rand.Next(operacoesDisponiveis.Count)];

            switch (cOperacao)
            {
                case '+':
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case '-':
                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;

                case '*':
                    fR = (iLB1 * iLB3);
                    lb2.Text = "*";
                    break;

                case '/':
                    int iQuociente = rand.Next(1, 10);
                    iLB3 = rand.Next(1, 10);
                    iLB1 = iLB3 * iQuociente;
                    fR = iQuociente;
                    lb2.Text = "÷";
                    break;
            } // fim do switch

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            txR.Text = "";
            IniciarTimer();
        } // fim função GerarJogo()


    }
}
