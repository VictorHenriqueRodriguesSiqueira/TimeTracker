using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace TimeTracker
{
    // Responsável SOMENTE por conversar com a API do Windows (user32.dll)
    // e descobrir qual janela está em foco.
    public class MonitorJanela
    {
        // ----- Chamadas à API do sistema (ficam escondidas dentro da classe) -----

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder texto, int tamanhoMaximo);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        // Atributo privado (encapsulamento)
        private readonly int _tamanhoBufferTitulo;

        // Construtor com parâmetro opcional
        public MonitorJanela(int tamanhoBufferTitulo = 256)
        {
            _tamanhoBufferTitulo = tamanhoBufferTitulo;
        }

        // Retorna um objeto JanelaAtiva com o app e o título da janela em foco.
        public JanelaAtiva ObterJanelaAtiva()
        {
            IntPtr hWnd = GetForegroundWindow();
            if (hWnd == IntPtr.Zero)
                return new JanelaAtiva("(nenhuma)", "");

            string titulo = LerTitulo(hWnd);
            string aplicativo = LerNomeDoProcesso(hWnd);

            return new JanelaAtiva(aplicativo, titulo);
        }

        private string LerTitulo(IntPtr hWnd)
        {
            var buffer = new StringBuilder(_tamanhoBufferTitulo);
            GetWindowText(hWnd, buffer, buffer.Capacity);
            string titulo = buffer.ToString();
            return string.IsNullOrWhiteSpace(titulo) ? "(sem título)" : titulo;
        }

        private string LerNomeDoProcesso(IntPtr hWnd)
        {
            try
            {
                GetWindowThreadProcessId(hWnd, out uint pid);
                return Process.GetProcessById((int)pid).ProcessName;
            }
            catch
            {
                // O processo pode ter fechado ou exigir permissão especial
                return "(desconhecido)";
            }
        }
    }
}