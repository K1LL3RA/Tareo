using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Entities.Vistas;
using Tareo.DataAccess.Interfaces.Base;

namespace Tareo.DataAccess.Interfaces
{
    public interface IValorizacionRepository: ITransaccionRepository<Valorizacion, int>
    {
        IEnumerable<VConceptoValorizacion> ListarConceptosFacturados(int id);
    }
}
