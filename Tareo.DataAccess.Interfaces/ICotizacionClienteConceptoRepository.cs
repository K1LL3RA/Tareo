using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces.Base;

namespace Tareo.DataAccess.Interfaces
{
    public interface ICotizacionClienteConceptoRepository: ITransaccionRepository<CotizacionClienteConcepto, int>
    {
        IEnumerable<CotizacionClienteConcepto> ListarRecursosAsignados(CotizacionClienteConcepto entity);
    }
}
