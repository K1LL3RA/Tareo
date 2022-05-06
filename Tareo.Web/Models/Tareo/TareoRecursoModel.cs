using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Tareo
{
    public class TareoRecursoModel
    {
        public string Key { get; set; }
        public int CodRecurso { get; set; }
        public string Nombres { get; set; }
        public string Posicion { get; set; }
        public IEnumerable<TareoViewModel> Tareos { get; set; }
    }
}
