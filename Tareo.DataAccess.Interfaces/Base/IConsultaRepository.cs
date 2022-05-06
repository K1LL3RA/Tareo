using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Interfaces.Base
{
    public interface IConsultaRepository<T, K> where T : class
    {
        T ObtenerPorId(K id);
        //T ObtenerPor(T entity);
        IEnumerable<T> ListarPor(T entity);
    }
}
