using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Entities
{
    public class Menu
    {
        public int Cod_Menu { get; set; }
        public string Titulo { get; set; }
        public string Icono { get; set; }
        public string Contralador { get; set; }
        public string Accion { get; set; }
        public int Orden { get; set; }
        public bool Vigente { get; set; }
        public int? Cod_Menu_Padre { get; set; }
    }
}
