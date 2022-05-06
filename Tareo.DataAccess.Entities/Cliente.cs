using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class Cliente: AuditoriaBase
    {
        public int Cod_Cliente { get; set; }
        public string Razon_Social { get; set; }
        public string Ruc { get; set; }
    }
}
