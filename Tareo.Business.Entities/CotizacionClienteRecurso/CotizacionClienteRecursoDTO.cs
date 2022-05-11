using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.FrenteClienteRecurso
{
    public class CotizacionClienteRecursoDTO: AuditoriaBaseDTO
    {
        public int CodCotizacionCliente { get; set; }
        public int CodRecurso { get; set; }
        public int CodCargoRecurso { get; set; }
        public int CodTipoPrecio { get; set; }
        public double Precio { get; set; }
        public bool Vigente { get; set; }
        public int? CantidadMeses { get; set; }
        public string Observacion { get; set; }
        public DateTime? FechaFinVigencia { get; set; }
    }
}
