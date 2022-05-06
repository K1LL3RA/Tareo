using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web
{
    public class APIMessage<T>
    {
        public APIHeader Header { get; set; }
        public T Respuesta { get; set; }
    }

    public class APIHeader
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
