using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities
{
    public class ResponseDTO<T>
    {
        public HeaderDTO Header { get; set; }
        public T Respuesta { get; set; }
    }
    public class HeaderDTO
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
    }
}
