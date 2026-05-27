using System;

namespace CadastroEventos.Models
{
    public class Evento
    {
        // Propriedades básicas
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataTermino { get; set; } = DateTime.Today;
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; } = string.Empty;
        public decimal CustoPorParticipante { get; set; }

        // Duração calculada com TimeSpan
        public TimeSpan DuracaoTimeSpan
            => DataTermino - DataInicio;

        public int DuracaoEmDias
            => (int)DuracaoTimeSpan.TotalDays;

        // Custo total calculado
        public decimal CustoTotal
            => CustoPorParticipante * NumeroParticipantes;
    }
}