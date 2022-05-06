using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Interfaces.Base
{
    public interface IMantenimientoRepository<T, K> : IConsultaRepository<T, K> where T : class
    {
        K Agregar(T entity);
        K Actualizar(T entity);
        K Eliminar(T entity);
    }
}
