using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CargoRecurso
{
    public class CargoRecursoModel: CargoRecursoBaseModel
    {
        public int CodTipoRecurso { get; set; }
    }
}
