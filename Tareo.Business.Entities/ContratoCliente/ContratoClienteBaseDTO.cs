using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.ContratoCliente
{
    public class ContratoClienteBaseDTO: AuditoriaBaseDTO
    {
        public int CodContratoCliente { get; set; }
        public string NumeroContrato { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaTermino { get; set; }
        public string CodMoneda { get; set; }
        public double MontoTotal { get; set; }
        public double? MontoUsado { get; set; }
        public double? MontoFacturado { get; set; }
    }
}
