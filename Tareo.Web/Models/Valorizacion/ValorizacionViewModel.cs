using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Web.Models.Tareo;
using Tareo.Web.Models.ValorizacionAdjunto;
using Tareo.Web.Models.ValorizacionConceptoCotizacion;

namespace Tareo.Web.Models.Valorizacion
{
    public class ValorizacionViewModel: ValorizacionModel
    {
        public string KeyCotizacionCliente { get; set; }
        [Display(Name = "Cotización")]
        public int CodCotizacionCliente { get; set; }
        [Display(Name = "Cliente")]
        public int CodCliente { get; set; }
        [Display(Name = "Unidad")]
        public int CodUnidadCliente { get; set; }
        [Display(Name = "Frente")]
        public int CodFrenteCliente { get; set; }
        public IEnumerable<TareoViewModel> Tareos { get; set; }
        public IEnumerable<ValorizacionConceptoCotizacionModel> Conceptos { get; set; }
        public IEnumerable<ValorizacionAdjuntoViewModel> Adjuntos { get; set; }
    }
}
