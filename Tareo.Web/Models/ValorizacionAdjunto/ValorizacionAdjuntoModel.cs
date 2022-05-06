using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.ValorizacionAdjunto
{
    public class ValorizacionAdjuntoModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodValorizacionAdjunto { get; set; }
        public int CodValorizacion { get; set; }
        public string TipoAdjunto { get; set; }
        public string Descripcion { get; set; }
        public string Ruta { get; set; }
    }
}
