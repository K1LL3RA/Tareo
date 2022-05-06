using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities.UsuarioMenu;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class UsuarioMenuBusiness : BaseBusiness, IUsuarioMenuBusiness
    {
        private readonly IUsuarioMenuRepository usuarioMenuRepository;
        public UsuarioMenuBusiness(IUsuarioMenuRepository usuarioMenuRepository)
        {
            this.usuarioMenuRepository = usuarioMenuRepository;
        }
        public UsuarioMenuSimpleConsultaRespuestaDTO ListarPor(UsuarioMenuDTO request)
        {
            var response = new UsuarioMenuSimpleConsultaRespuestaDTO();
            try
            {
                response.Respuesta = usuarioMenuRepository.ListarPor(new UsuarioMenu { Usuario = request.Usuario })
                    .Select(x => BusinessHelper.MapEntity<UsuarioMenu, UsuarioMenuSimpleDTO>(x));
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
