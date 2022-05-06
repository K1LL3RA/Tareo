using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.ValorizacionAdjunto
{
    public class ValorizacionAdjuntoDTO: AuditoriaBaseDTO
    {
        public int CodValorizacionAdjunto { get; set; }
        public int CodValorizacion { get; set; }
        public string TipoAdjunto { get; set; }
        public string Descripcion { get; set; }
        public string Ruta { get; set; }
    }
}
