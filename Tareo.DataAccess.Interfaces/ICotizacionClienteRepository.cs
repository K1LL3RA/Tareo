using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces.Base;

namespace Tareo.DataAccess.Interfaces
{
    public interface ICotizacionClienteRepository: ITransaccionRepository<CotizacionCliente, int>
    {
        void ActualizarMontoFacturado(CotizacionCliente entity);
    }
}
