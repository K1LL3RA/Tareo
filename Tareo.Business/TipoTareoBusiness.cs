using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.TipoTareo;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class TipoTareoBusiness : BaseBusiness, ITipoTareoBusiness
    {
        private readonly ITipoTareoRepository tipoTareoRepository;
        public TipoTareoBusiness(ITipoTareoRepository tipoTareoRepository)
        {
            this.tipoTareoRepository = tipoTareoRepository;
        }
        public ResponseDTO<IEnumerable<TipoTareoDTO>> ListarPor()
        {
            var response = new ResponseDTO<IEnumerable<TipoTareoDTO>>();
            try
            {
                response.Respuesta = tipoTareoRepository.ListarPor(new TipoTareo())
                    .Select(x => BusinessHelper.MapEntity<TipoTareo, TipoTareoDTO>(x));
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
