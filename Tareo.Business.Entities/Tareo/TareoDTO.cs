using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Tareo
{
    public class TareoDTO: AuditoriaBaseDTO
    {
        public int CodTareo { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodRecurso { get; set; }
        public string CodTipoTareo { get; set; }
        public int? CodValorizacion { get; set; }
        public DateTime Fecha { get; set; }
        public bool Facturable { get; set; }
        public double? MontoTotal { get; set; }
    }
}
