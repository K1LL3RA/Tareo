using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Interfaces.Base
{
    public interface ITransaccionRepository<T, K> : IMantenimientoRepository<T, K> where T : class
    {
        object BeginTransaction(object transacion = null, bool serializable = false);
        void Commit();
        void Rollback();
    }
}
