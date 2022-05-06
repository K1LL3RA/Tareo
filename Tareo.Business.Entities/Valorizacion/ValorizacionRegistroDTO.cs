using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities.Tareo;
using Tareo.Business.Entities.ValorizacionAdjunto;
using Tareo.Business.Entities.ValorizacionConceptoCotizacion;

namespace Tareo.Business.Entities.Valorizacion
{
    public class ValorizacionRegistroDTO : ValorizacionDTO
    {
        //public int CodContratoCliente { get; set; }
        public IEnumerable<TareoDTO> Tareos { get; set; }
        public IEnumerable<ValorizacionConceptoCotizacionDTO> Conceptos { get; set; }
        public IEnumerable<ValorizacionAdjuntoDTO> Adjuntos { get; set; }
    }
}
