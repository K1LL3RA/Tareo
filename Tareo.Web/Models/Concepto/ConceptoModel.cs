using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Concepto
{
    public class ConceptoModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodConcepto { get; set; }
        [Display(Name = "Concepto")]
        public string Concepto { get; set; }
        [Display(Name = "Tipo de Recurso")]
        public int CodTipoRecurso { get; set; }
    }
}
