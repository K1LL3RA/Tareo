using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.UnidadCliente
{
    public class UnidadClienteConsultaRespuestaDTO: ResponseDTO<UnidadClienteDTO>
    {
    }
    public class UnidadClienteConsultaDTO
    {
        public int CodCliente { get; set; }
    }
}
