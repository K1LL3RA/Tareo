using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.ContratoCliente;

namespace Tareo.Business.Interfaces
{
    public interface IContratoClienteBusiness
    {
        ResponseDTO<IEnumerable<ContratoClienteSimpleDTO>> ListarPor(ContratoClienteConsultaDTO request);
        ResponseDTO<ContratoClienteDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(ContratoClienteRegistroDTO request);
        ResponseDTO<int> Actualizar(ContratoClienteRegistroDTO request);
    }
}
