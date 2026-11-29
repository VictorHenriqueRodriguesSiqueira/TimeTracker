using System;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace TimeTracker
{
    // Responsável SOMENTE por enviar e-mails via SMTP.
    public class ServicoEmail
    {
        // Associação: o serviço "tem uma" configuração
        private readonly ConfiguracaoEmail _configuracao;

        public ServicoEmail(ConfiguracaoEmail configuracao)
        {
            _configuracao = configuracao;
        }

        //Envia o e-mail para o próprio usuário. Retorna true se deu certo
        public bool EnviarParaOProprioUsuario(string assunto, string corpo, string caminhoAnexo)
        {
            try
            {
                using (var mensagem = new MailMessage(_configuracao.Usuario, _configuracao.Usuario))
                {
                    mensagem.Subject = assunto;
                    mensagem.Body = corpo;
                    mensagem.SubjectEncoding = Encoding.UTF8;
                    mensagem.BodyEncoding = Encoding.UTF8;

                    if (!string.IsNullOrEmpty(caminhoAnexo) && System.IO.File.Exists(caminhoAnexo))
                        mensagem.Attachments.Add(new Attachment(caminhoAnexo));

                    // Garante TLS 1.2 (necessário no .NET Framework mais antigo para o Gmail)
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                    using (var smtp = new SmtpClient(_configuracao.Host, _configuracao.Porta))
                    {
                        smtp.EnableSsl = true;
                        smtp.Credentials = new NetworkCredential(_configuracao.Usuario, _configuracao.Senha);
                        smtp.Send(mensagem);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Falha ao enviar e-mail: " + ex.Message);
                return false;
            }
        }
    }
}