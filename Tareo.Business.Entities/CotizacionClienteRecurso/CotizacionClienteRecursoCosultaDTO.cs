using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.FrenteClienteRecurso
{
    public class CotizacionClienteRecursoCosultaDTO
    {
        public int CodCotizacionCliente { get; set; }
    }
    public class CotizacionClienteRecursoSimpleDTO : CotizacionClienteRecursoDTO
    {
        public string Nombres { get; set; }
        public string TipoRecurso { get; set; }
        public string CargoRecurso { get; set; }
        public string TipoPrecio { get; set; }
        public int CodTipoRecurso { get; set; }
    }
    public class CotizacionClienteRecursoAsignadoCosultaDTO
    {
        public int CodRecurso { get; set; }
        public bool Vigente { get; set; }
    }
    public class CotizacionClienteRecursoAsignadoDTO : CotizacionClienteRecursoDTO
    {
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public string RazonSocial { get; set; }
    }
}
