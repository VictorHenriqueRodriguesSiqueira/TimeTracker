namespace TimeTracker
{
    // Representa uma "foto" da janela que está em foco em um instante.
    // É imutável: os valores são definidos no construtor e só podem ser lidos depois.
    public class JanelaAtiva
    {
        // Encapsulamento: propriedades somente leitura (sem set público)
        public string Aplicativo { get; }
        public string Titulo { get; }

        // Construtor
        public JanelaAtiva(string aplicativo, string titulo)
        {
            Aplicativo = aplicativo;
            Titulo = titulo;
        }

        // Método: duas janelas são "a mesma aplicação" se o nome do processo for igual
        public bool MesmoAplicativoQue(JanelaAtiva outra)
        {
            return outra != null && Aplicativo == outra.Aplicativo;
        }
    }
}