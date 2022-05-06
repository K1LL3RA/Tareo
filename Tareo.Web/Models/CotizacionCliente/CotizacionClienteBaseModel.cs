using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CotizacionCliente
{
    public class CotizacionClienteBaseModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodCotizacionCliente { get; set; }
        [Display(Name = "Número")]
        public string Numero { get; set; }
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Moneda")]
        public string CodMoneda { get; set; }
        [Display(Name = "Monto Total")]
        public double MontoTotal { get; set; }
        [Display(Name = "Monto Usado")]
        public double? MontoUsado { get; set; }
        [Display(Name = "Monto Facturado")]
        public double? MontoFacturado { get; set; }
        public string Adjunto { get; set; }
    }
}
