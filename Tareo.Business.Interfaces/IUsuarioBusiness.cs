using System;
using Tareo.Business.Entities.Usuario;

namespace Tareo.Business.Interfaces
{
    public interface IUsuarioBusiness
    {
        UsuarioConsultaRespuestaDTO ObtenerUsuarioLogin(UsuarioDTO request);
    }
}
