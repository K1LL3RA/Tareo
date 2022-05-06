using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.UnidadCliente;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class UnidadClienteBusiness : BaseBusiness, IUnidadClienteBusiness
    {
        private readonly IUnidadClienteRepository unidadClienteRepository;
        public UnidadClienteBusiness(IUnidadClienteRepository unidadClienteRepository)
        {
            this.unidadClienteRepository = unidadClienteRepository;
        }
        public ResponseDTO<IEnumerable<UnidadClienteDTO>> ListarPor(UnidadClienteConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<UnidadClienteDTO>>();
            try
            {
                response.Respuesta = unidadClienteRepository.ListarPor(new UnidadCliente { Cod_Cliente = request.CodCliente })
                    .Select(x => BusinessHelper.MapEntity<UnidadCliente, UnidadClienteDTO>(x));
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
