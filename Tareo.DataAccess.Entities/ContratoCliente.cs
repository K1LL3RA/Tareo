using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class ContratoCliente: AuditoriaBase
    {
        public int Cod_Contrato_Cliente { get; set; }
        public int Cod_Cliente { get; set; }
        public int Cod_Centro_Costo { get; set; }
        public string Numero_Contrato { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Termino { get; set; }
        public string Cod_Moneda { get; set; }
        public double Monto_Total { get; set; }
        public double? Monto_Usado { get; set; }
        public double? Monto_Facturado { get; set; }
        public string Sponsor { get; set; }
        public string Jefe_Proyecto { get; set; }
        public CentroCosto CentroCosto { get; set; }
        public Cliente Cliente { get; set; }
    }
}
