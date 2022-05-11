using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.FrenteClienteRecurso
{
    public class CotizacionClienteRecursoModel: AuditoriaBaseModel
    {
        public string KeyCotizacionCliente { get; set; }
        public string KeyRecurso { get; set; }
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
