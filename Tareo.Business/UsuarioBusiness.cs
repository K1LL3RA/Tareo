using System;
using System.Text;
using Tareo.Business.Base;
using Tareo.Business.Entities.Usuario;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class UsuarioBusiness : BaseBusiness, IUsuarioBusiness
    {
        private readonly IUsuarioRepository usuarioRepository;
        public UsuarioBusiness(IUsuarioRepository usuarioRepository)
        {
            this.usuarioRepository = usuarioRepository;
        }
        public UsuarioConsultaRespuestaDTO ObtenerUsuarioLogin(UsuarioDTO request)
        {
            var response = new UsuarioConsultaRespuestaDTO();
            try
            {
                var usuario = usuarioRepository.ObtenerUsuarioLogin(request.Usuario.Trim().ToLower());
                if(usuario != null)
                {
                    if(usuario.Contrasena == Convert.ToBase64String(Encoding.UTF8.GetBytes(request.Contrasena)))
                    {
                        response.Respuesta = BusinessHelper.MapEntity<Usuario, UsuarioDTO>(usuario);
                        response.Header = HeaderOk();
                    }
                    else
                        response.Header = HeaderError($"La contraseña es incorrecta");
                }
                else
                    response.Header = HeaderError($"El usuario {request.Usuario} no existe en el sistema");
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
    }
}
