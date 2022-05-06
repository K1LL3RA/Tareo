using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Web.Models.CotizacionClienteConcepto;
using Tareo.Web.Models.FrenteClienteRecurso;

namespace Tareo.Web.Models.CotizacionCliente
{
    public class CotizacionClienteViewModel: CotizacionClienteModel
    {
        public string KeyFrenteCliente { get; set; }
        public IFormFile FileAdjunto { get; set; }
        [Display(Name = "Cliente")]
        public int CodCliente { get; set; }
        [Display(Name = "Unidad")]
        public int CodUnidadCliente { get; set; }
        public IEnumerable<CotizacionClienteRecursoModel> Recursos { get; set; }
        public IEnumerable<CotizacionClienteConceptoModel> Conceptos { get; set; }
    }
}
