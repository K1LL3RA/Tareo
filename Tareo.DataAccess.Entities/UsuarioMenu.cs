using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Entities
{
    public class UsuarioMenu
    {
        public string Usuario { get; set; }
        public int Cod_Menu { get; set; }
        public Menu Menu { get; set; }
    }
}
