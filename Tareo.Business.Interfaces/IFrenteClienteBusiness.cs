using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteCliente;

namespace Tareo.Business.Interfaces
{
    public interface IFrenteClienteBusiness
    {
        ResponseDTO<IEnumerable<FrenteClienteSimpleDTO>> ListarPor(FrenteClienteConsultaDTO request);
        ResponseDTO<FrenteClienteCompletoDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(FrenteClienteDTO request);
        ResponseDTO<int> Actualizar(FrenteClienteDTO request);
    }
}
