using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Valorizacion
{
    public class ValorizacionConsultaDTO
    {
        public int CodCliente { get; set; }
        public int CodUnidadCliente { get; set; }
        public int CodFrenteCliente { get; set; }
        public int CodCotizacionCliente { get; set; }
        public string FechaInicio { get; set; }
        public string FechaTermino { get; set; }
    }
    public class ValorizacionSimpleDTO: ValorizacionDTO
    {
        public string FrenteCliente { get; set; }
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public string NumeroContrato { get; set; }
        public string UnidadCliente { get; set; }
    }
}
