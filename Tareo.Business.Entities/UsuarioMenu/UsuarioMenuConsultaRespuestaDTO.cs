using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.UsuarioMenu
{
    public class UsuarioMenuConsultaRespuestaDTO: ResponseDTO<UsuarioMenuDTO>
    {
    }
    public class UsuarioMenuSimpleConsultaRespuestaDTO : ResponseDTO<IEnumerable<UsuarioMenuSimpleDTO>>
    {
    }
    public class UsuarioMenuSimpleDTO: UsuarioMenuDTO
    {
        public string Titulo { get; set; }
        public string Icono { get; set; }
        public string Contralador { get; set; }
        public string Accion { get; set; }
        public int? CodMenuPadre { get; set; }
    }
}
