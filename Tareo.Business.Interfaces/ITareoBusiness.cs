using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Tareo;

namespace Tareo.Business.Interfaces
{
    public interface ITareoBusiness
    {
        ResponseDTO<IEnumerable<TareoRecursoDTO>> ListarPor(TareoConsultaDTO request);
        ResponseDTO<TareoDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(IEnumerable<TareoDTO> request);
        ResponseDTO<int> Actualizar(IEnumerable<TareoDTO> request);
        ResponseDTO<int> Eliminar(IEnumerable<TareoDTO> request);
    }
}
