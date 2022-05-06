using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Recurso
{
    public class RecursoModel: RecursoBaseModel
    {
        public string Comentarios { get; set; }
    }
}
