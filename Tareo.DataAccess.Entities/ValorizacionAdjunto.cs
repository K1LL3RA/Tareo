using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class ValorizacionAdjunto: AuditoriaBase
    {
        public int Cod_Valorizacion_Adjunto { get; set; }
        public int Cod_Valorizacion { get; set; }
        public string Tipo_Adjunto { get; set; }
        public string Descripcion { get; set; }
        public string Ruta { get; set; }
    }
}
