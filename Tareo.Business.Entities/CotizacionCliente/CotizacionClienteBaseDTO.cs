using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CotizacionCliente
{
    public class CotizacionClienteBaseDTO: AuditoriaBaseDTO
    {
        public int CodCotizacionCliente { get; set; }
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public string CodMoneda { get; set; }
        public double MontoTotal { get; set; }
        public double? MontoUsado { get; set; }
        public double? MontoFacturado { get; set; }
        public string Adjunto { get; set; }
    }
}
