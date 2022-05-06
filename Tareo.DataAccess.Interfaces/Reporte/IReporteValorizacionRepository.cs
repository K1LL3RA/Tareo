using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Entities.Vistas;

namespace Tareo.DataAccess.Interfaces.Reporte
{
    public interface IReporteValorizacionRepository
    {
        IEnumerable<VReporteValorizacionRecurso> ListarRecursos(Valorizacion entity);
    }
}
