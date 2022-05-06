using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteClienteRecurso;

namespace Tareo.Business.Interfaces
{
    public interface ICotizacionClienteRecursoBusiness
    {
        ResponseDTO<IEnumerable<CotizacionClienteRecursoSimpleDTO>> ListarPor(CotizacionClienteRecursoCosultaDTO request);
        ResponseDTO<IEnumerable<CotizacionClienteRecursoAsignadoDTO>> ListarRecursosAsignados(CotizacionClienteRecursoAsignadoCosultaDTO request);
    }
}
