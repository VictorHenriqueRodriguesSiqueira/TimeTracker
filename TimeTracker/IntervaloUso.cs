using System;

namespace TimeTracker
{
    // Representa um período contínuo em que uma janela ficou em foco.
    public class IntervaloUso
    {
        public JanelaAtiva Janela { get; }   // Associação com a classe JanelaAtiva
        public DateTime Inicio { get; }
        public DateTime Fim { get; }

        // Propriedade calculada (não guarda valor, calcula na hora)
        public TimeSpan Duracao
        {
            get { return Fim - Inicio; }
        }

        public IntervaloUso(JanelaAtiva janela, DateTime inicio, DateTime fim)
        {
            Janela = janela;
            Inicio = inicio;
            Fim = fim;
        }
    }
}