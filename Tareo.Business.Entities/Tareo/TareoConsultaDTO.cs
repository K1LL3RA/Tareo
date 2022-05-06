using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Tareo
{
    public class TareoConsultaDTO
    {
        public int CodFrenteCliente { get; set; }
        public int CodCliente { get; set; }
        public int CodUnidadCliente { get; set; }
        public int CodCotizacionCliente { get; set; }
        public string FechaDesde { get; set; }
        public string FechaHasta { get; set; }
    }
    public class TareoCompletoDTO: TareoDTO
    {
        public int CantidadConcepto { get; set; }
    }
    public class TareoRecursoDTO
    {
        public int CodRecurso { get; set; }
        public string Nombres { get; set; }
        public string Posicion { get; set; }
        public IEnumerable<TareoCompletoDTO> Tareos { get; set; }
    }

}
