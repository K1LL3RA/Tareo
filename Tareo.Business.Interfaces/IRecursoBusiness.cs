using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Recurso;

namespace Tareo.Business.Interfaces
{
    public interface IRecursoBusiness
    {
        ResponseDTO<IEnumerable<RecursoSimpleDTO>> ListarPor(RecursoConsultaDTO request);
        ResponseDTO<RecursoDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(RecursoDTO request);
        ResponseDTO<int> Actualizar(RecursoDTO request);
    }
}
