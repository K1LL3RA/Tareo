using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Recurso
{
    public class RecursoBaseModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodRecurso { get; set; }
        [Display(Name = "Código Recurso OCA")]
        public string CodRecursoOCA { get; set; }
        public string Nombres { get; set; }
        public double? Sueldo { get; set; }
        public string Proveedor { get; set; }
        [Display(Name = "Moneda")]
        public string CodMoneda { get; set; }
        [Display(Name = "Costo Diario")]
        public double? CostoDiario { get; set; }
        [Display(Name = "Tipo Recurso")]
        public int CodTipoRecurso { get; set; }
    }
}
