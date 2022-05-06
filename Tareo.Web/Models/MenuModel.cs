using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models
{
    public class MenuModel
    {
        public int CodMenu { get; set; }
        public string Titulo { get; set; }
        public string Icono { get; set; }
        public string Contralador { get; set; }
        public string Accion { get; set; }
        public int? CodMenuPadre { get; set; }
    }
}
