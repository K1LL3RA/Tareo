using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CotizacionCliente
{
    public class CotizacionClienteConsultaDTO
    {
        public int CodUnidadCliente { get; set; }
        public int CodFrenteCliente { get; set; }
        public int CodContratoCliente { get; set; }
        public int CodCliente { get; set; }
        public string Descripcion { get; set; }
        public string Usuario { get; set; }
    }
    public class CotizacionClienteSimpleDTO : CotizacionClienteBaseDTO
    {
        public string FrenteCliente { get; set; }
        public string UnidadCliente { get; set; }
        public string Contrato { get; set; }
        public string RazonSocial { get; set; }
    }
}
