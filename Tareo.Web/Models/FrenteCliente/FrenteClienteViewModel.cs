using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Web.Models.FrenteClienteRecurso;

namespace Tareo.Web.Models.FrenteCliente
{
    public class FrenteClienteViewModel: FrenteClienteModel
    {
        [Display(Name = "Cliente")]
        public int CodCliente { get; set; }
    }
}
