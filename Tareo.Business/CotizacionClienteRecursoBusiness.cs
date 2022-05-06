using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteClienteRecurso;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class CotizacionClienteRecursoBusiness : BaseBusiness, ICotizacionClienteRecursoBusiness
    {
        private readonly ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository;
        public CotizacionClienteRecursoBusiness(ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository)
        {
            this.cotizacionClienteRecursoRepository = cotizacionClienteRecursoRepository;
        }

        public ResponseDTO<IEnumerable<CotizacionClienteRecursoSimpleDTO>> ListarPor(CotizacionClienteRecursoCosultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<CotizacionClienteRecursoSimpleDTO>>();
            try
            {
                response.Respuesta = cotizacionClienteRecursoRepository.ListarPor(new CotizacionClienteRecurso { Cod_Cotizacion_Cliente = request.CodCotizacionCliente })
                    .Select(x => BusinessHelper.MapEntity<CotizacionClienteRecurso, CotizacionClienteRecursoSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<CotizacionClienteRecursoAsignadoDTO>> ListarRecursosAsignados(CotizacionClienteRecursoAsignadoCosultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<CotizacionClienteRecursoAsignadoDTO>>();
            try
            {
                response.Respuesta = cotizacionClienteRecursoRepository.ListarRecursosAsignados(new CotizacionClienteRecurso { Cod_Recurso = request.CodRecurso, Vigente = request.Vigente })
                    .Select(x => BusinessHelper.MapEntity<CotizacionClienteRecurso, CotizacionClienteRecursoAsignadoDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
    }
}
