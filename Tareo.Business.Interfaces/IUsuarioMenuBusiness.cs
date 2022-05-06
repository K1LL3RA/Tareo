using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities.UsuarioMenu;

namespace Tareo.Business.Interfaces
{
    public interface IUsuarioMenuBusiness
    {
        UsuarioMenuSimpleConsultaRespuestaDTO ListarPor(UsuarioMenuDTO request);
    }
}
