using System;
using System.IO;

namespace TimeTracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TIME TRACKER ===");

            // ----- CONFIGURE AQUI (use senha de app do Gmail, não a senha normal) -----
            var configEmail = new ConfiguracaoEmail(
                host: "smtp.gmail.com",
                porta: 587,
                usuario: "preencha com seu e-mail",
                senha: "preencha com seu token");

            // ----- Criação dos objetos (cada um com sua responsabilidade) -----
            var monitor = new MonitorJanela();
            var log = new ArquivoLog(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log_atividades.txt"));
            var resumo = new ResumoUso();
            var email = new ServicoEmail(configEmail);

            // ----- A sessão usa todos eles (associação entre classes) -----
            var sessao = new SessaoMonitoramento(monitor, log, resumo, email);
            sessao.Executar();

            Console.WriteLine(Environment.NewLine + "Pressione qualquer tecla para fechar.");
            Console.ReadKey(true);
        }
    }
}