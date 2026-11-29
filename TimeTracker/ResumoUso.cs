using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TimeTracker
{
    // Acumula o tempo de uso por aplicação e gera o texto do resumo final.

    public class ResumoUso
    {
        // Atributo privado: ninguém de fora mexe direto no dicionário
        private readonly Dictionary<string, TimeSpan> _tempoPorApp;

        public ResumoUso()
        {
            _tempoPorApp = new Dictionary<string, TimeSpan>();
        }

        public void Adicionar(IntervaloUso intervalo)
        {
            string app = intervalo.Janela.Aplicativo;

            if (_tempoPorApp.ContainsKey(app))
                _tempoPorApp[app] += intervalo.Duracao;
            else
                _tempoPorApp[app] = intervalo.Duracao;
        }

        public string Gerar(DateTime inicioSessao, DateTime fimSessao)
        {
            var sb = new StringBuilder();
            sb.AppendLine("===== RESUMO DE USO =====");
            sb.AppendLine("Início: " + inicioSessao.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine("Fim:    " + fimSessao.ToString("dd/MM/yyyy HH:mm:ss"));
            sb.AppendLine("Duração total: " + FormatarTempo(fimSessao - inicioSessao));
            sb.AppendLine();

            double totalSegundos = _tempoPorApp.Values.Sum(t => t.TotalSeconds);

            foreach (var item in _tempoPorApp.OrderByDescending(x => x.Value))
            {
                double percentual = totalSegundos > 0
                    ? item.Value.TotalSeconds / totalSegundos * 100
                    : 0;

                sb.AppendLine(string.Format("{0,-25} {1}  ({2:F1}%)",
                    item.Key, FormatarTempo(item.Value), percentual));
            }

            return sb.ToString();
        }

        // Método estático: não depende de nenhum objeto, apenas formata um tempo
        public static string FormatarTempo(TimeSpan tempo)
        {
            return string.Format("{0:00}:{1:00}:{2:00}",
                (int)tempo.TotalHours, tempo.Minutes, tempo.Seconds);
        }
    }
}