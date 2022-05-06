using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.ValorizacionAdjunto;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class ValorizacionAdjuntoBusiness : BaseBusiness, IValorizacionAdjuntoBusiness
    {
        private readonly IValorizacionAdjuntoRepository valorizacionAdjuntoRepository;
        public ValorizacionAdjuntoBusiness(IValorizacionAdjuntoRepository valorizacionAdjuntoRepository)
        {
            this.valorizacionAdjuntoRepository = valorizacionAdjuntoRepository;
        }
        public ResponseDTO<IEnumerable<ValorizacionAdjuntoDTO>> ListarPor(ValorizacionAdjuntoConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<ValorizacionAdjuntoDTO>>();
            try
            {
                response.Respuesta = valorizacionAdjuntoRepository.ListarPor(new ValorizacionAdjunto { Cod_Valorizacion = request.CodValorizacion })
                    .Select(x => BusinessHelper.MapEntity<ValorizacionAdjunto, ValorizacionAdjuntoDTO>(x));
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
