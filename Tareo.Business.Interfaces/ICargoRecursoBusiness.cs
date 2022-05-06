using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CargoRecurso;

namespace Tareo.Business.Interfaces
{
    public interface ICargoRecursoBusiness
    {
        ResponseDTO<IEnumerable<CargoRecursoSimpleDTO>> ListarPor(CargoRecursoConsultaDTO request);
        ResponseDTO<CargoRecursoDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(CargoRecursoDTO request);
        ResponseDTO<int> Actualizar(CargoRecursoDTO request);
    }
}
