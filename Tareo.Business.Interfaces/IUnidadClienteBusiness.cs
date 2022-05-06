using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.UnidadCliente;

namespace Tareo.Business.Interfaces
{
    public interface IUnidadClienteBusiness
    {
        ResponseDTO<IEnumerable<UnidadClienteDTO>> ListarPor(UnidadClienteConsultaDTO request);
    }
}
