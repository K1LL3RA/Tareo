using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CotizacionClienteConcepto;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class CotizacionClienteConceptoBusiness : BaseBusiness, ICotizacionClienteConceptoBusiness
    {
        private readonly ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository;
        public CotizacionClienteConceptoBusiness(ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository)
        {
            this.cotizacionClienteConceptoRepository = cotizacionClienteConceptoRepository;
        }
        public ResponseDTO<IEnumerable<CotizacionClienteConceptoSimpleDTO>> ListarPor(CotizacionClienteConceptoConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<CotizacionClienteConceptoSimpleDTO>>();
            try
            {
                response.Respuesta = cotizacionClienteConceptoRepository.ListarPor(new CotizacionClienteConcepto { Cod_Cotizacion_Cliente = request.CodCotizacionCliente })
                    .Select(x => BusinessHelper.MapEntity<CotizacionClienteConcepto, CotizacionClienteConceptoSimpleDTO>(x));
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
