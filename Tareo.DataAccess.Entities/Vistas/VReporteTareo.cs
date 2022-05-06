using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Entities.Vistas
{
    public class VReporteTareo
    {
        public DateTime Fecha { get; set; }
        public string Cod_Tipo_Tareo { get; set; }
        public int Cod_Recurso { get; set; }
        public int Cod_Valorizacion { get; set; }
        public bool Facturable { get; set; }
        public string Cargo_Recurso { get; set; }
        public string Nombres { get; set; }
        public string Frente_Cliente { get; set; }
        public string Unidad_Cliente { get; set; }
        public int Cod_Frente_Cliente { get; set; }
        public int Cod_Unidad_Cliente { get; set; }
    }
}
