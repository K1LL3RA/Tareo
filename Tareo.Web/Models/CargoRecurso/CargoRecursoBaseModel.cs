using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CargoRecurso
{
    public class CargoRecursoBaseModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodCargoRecurso { get; set; }
        public int CodContratoCliente { get; set; }
        [Display(Name = "Cargo Recurso")]
        public string CargoRecurso { get; set; }
    }
}
