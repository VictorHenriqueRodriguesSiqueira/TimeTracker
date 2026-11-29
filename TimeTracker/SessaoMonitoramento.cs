using System;
using System.Threading;

namespace TimeTracker
{
    // Coordena o monitoramento: usa o monitor de janelas, o log, o resumo e o e-mail.
    // Não sabe COMO cada um funciona, apenas pede para eles fazerem seu trabalho.
    public class SessaoMonitoramento
    {
        // Associações (composição por injeção no construtor)
        private readonly MonitorJanela _monitor;
        private readonly ArquivoLog _log;
        private readonly ResumoUso _resumo;
        private readonly ServicoEmail _email;

        // Estado interno da sessão
        private JanelaAtiva _janelaAtual;
        private DateTime _inicioJanelaAtual;
        private readonly int _intervaloVerificacaoMs;

        public SessaoMonitoramento(MonitorJanela monitor, ArquivoLog log,
                                   ResumoUso resumo, ServicoEmail email,
                                   int intervaloVerificacaoMs = 1000)
        {
            _monitor = monitor;
            _log = log;
            _resumo = resumo;
            _email = email;
            _intervaloVerificacaoMs = intervaloVerificacaoMs;
        }

        public void Executar()
        {
            DateTime inicioSessao = DateTime.Now;
            _log.Escrever(Environment.NewLine + "===== Sessão iniciada em " +
                          inicioSessao.ToString("dd/MM/yyyy HH:mm:ss") + " =====");

            Console.WriteLine("Monitorando a janela ativa. Pressione 'Q' para encerrar." + Environment.NewLine);

            MonitorarAteUsuarioEncerrar();

            DateTime fimSessao = DateTime.Now;
            string textoResumo = _resumo.Gerar(inicioSessao, fimSessao);

            Console.WriteLine(Environment.NewLine + textoResumo);
            _log.Escrever(Environment.NewLine + textoResumo);

            Console.WriteLine("Enviando relatório por e-mail...");
            bool enviado = _email.EnviarParaOProprioUsuario(
                "Relatório de uso - " + fimSessao.ToString("dd/MM/yyyy HH:mm"),
                textoResumo,
                _log.Caminho);

            if (enviado)
                Console.WriteLine("E-mail enviado com sucesso!");
        }

        private void MonitorarAteUsuarioEncerrar()
        {
            while (!UsuarioPediuParaSair())
            {
                JanelaAtiva janela = _monitor.ObterJanelaAtiva();

                if (!janela.MesmoAplicativoQue(_janelaAtual))
                {
                    FecharIntervaloAtual();

                    _janelaAtual = janela;
                    _inicioJanelaAtual = DateTime.Now;

                    Console.WriteLine(string.Format("[{0:HH:mm:ss}] Em uso: {1} - {2}",
                        DateTime.Now, janela.Aplicativo, janela.Titulo));
                }

                Thread.Sleep(_intervaloVerificacaoMs);
            }

            // Ao sair, fecha o último intervalo que ainda estava aberto
            FecharIntervaloAtual();
        }

        // Cria o IntervaloUso, manda para o resumo e para o log
        private void FecharIntervaloAtual()
        {
            if (_janelaAtual == null)
                return;

            var intervalo = new IntervaloUso(_janelaAtual, _inicioJanelaAtual, DateTime.Now);
            _resumo.Adicionar(intervalo);
            _log.RegistrarIntervalo(intervalo);
        }

        private bool UsuarioPediuParaSair()
        {
            return Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q;
        }
    }
}