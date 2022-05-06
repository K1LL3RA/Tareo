using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class TipoCambio: AuditoriaBase
    {
        public int Cod_Tipo_Cambio { get; set; }
        public string Cod_Moneda_Origen { get; set; }
        public string Cod_Moneda_Destino { get; set; }
        public double Precio { get; set; }
        public bool Multiplicar { get; set; }
        public bool Vigente { get; set; }
        public DateTime? Fecha_Fin_Vigencia { get; set; }
    }
}
