using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Reserva
    {
        public Guid Id { get; set; }
        public string Local { get; set; } = string.Empty;
        public string Sala { get; set; } = string.Empty;
        public DateTime DataHoraInicio { get; set; }
        public DateTime DataHoraFim { get; set; }
        public string Responsavel { get; set; } = string.Empty;
        public bool Cafe { get; set; }
        public int? QuantidadePessoas { get; set; }
        public string? Descricao { get; set; }
    }
}
