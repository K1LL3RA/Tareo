using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities.TareoConceptoCotizacion;

namespace Tareo.Business.Entities.Valorizacion
{
    public class ValorizacionRecursoDTO
    {
        public int CodRecurso { get; set; }
        public string Nombres { get; set; }
        public string CargoRecurso { get; set; }
        public int DiasValorizados { get; set; }
        public int DiasFacturables { get; set; }
        public double MontoTareo { get; set; }
        public double MontoConceptoManual { get; set; }
        public double MontoConceptoTareo { get; set; }
        public string CodMoneda { get; set; }
        public double? PrecioTipoCambio { get; set; }
        public string CodMonedaTipoCambio { get; set; }
        public IEnumerable<TareoConceptoCotizacionDTO> ConceptoCotizacion { get; set; }
    }
}
