namespace TimeTracker
{
    // Guarda os dados de configuração do servidor SMTP e da conta do usuário.
    public class ConfiguracaoEmail
    {
        public string Host { get; }
        public int Porta { get; }
        public string Usuario { get; }
        public string Senha { get; }

        public ConfiguracaoEmail(string host, int porta, string usuario, string senha)
        {
            Host = host;
            Porta = porta;
            Usuario = usuario;
            Senha = senha;
        }
    }
}