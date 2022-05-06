using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Cliente;

namespace Tareo.Business.Interfaces
{
    public interface IClienteBusiness
    {
        ResponseDTO<IEnumerable<ClienteDTO>> ListarPor(ClienteConsultaDTO request);
        ResponseDTO<ClienteDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(ClienteRegistroDTO request);
        ResponseDTO<int> Actualizar(ClienteRegistroDTO request);
    }
}
