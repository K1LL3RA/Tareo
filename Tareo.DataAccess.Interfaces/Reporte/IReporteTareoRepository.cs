using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Reporte;
using Tareo.DataAccess.Entities.Vistas;

namespace Tareo.DataAccess.Interfaces.Reporte
{
    public interface IReporteTareoRepository
    {
        IEnumerable<VReporteTareo> ListarTareos(FiltroReporteTareo entity);
    }
}
