using System;
using System.IO;

namespace TimeTracker
{
    // Responsável SOMENTE por gravar informações no arquivo de log.
    public class ArquivoLog
    {
        public string Caminho { get; }

        public ArquivoLog(string caminho)
        {
            Caminho = caminho;
        }

        public bool Existe()
        {
            return File.Exists(Caminho);
        }

        public void Escrever(string texto)
        {
            File.AppendAllText(Caminho, texto + Environment.NewLine);
        }

        public void RegistrarIntervalo(IntervaloUso intervalo)
        {
            string linha = string.Format("{0:HH:mm:ss} -> {1:HH:mm:ss} | {2} | {3} | {4}",
                intervalo.Inicio,
                intervalo.Fim,
                ResumoUso.FormatarTempo(intervalo.Duracao),
                intervalo.Janela.Aplicativo,
                intervalo.Janela.Titulo);

            Escrever(linha);
        }
    }
}