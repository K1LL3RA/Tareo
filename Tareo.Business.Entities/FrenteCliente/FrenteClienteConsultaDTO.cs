using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.FrenteCliente
{
    public class FrenteClienteConsultaDTO
    {
        public int CodCliente { get; set; }
        public int CodUnidadCliente { get; set; }
        public string NumeroContrato { get; set; }
        public string FrenteCliente { get; set; }
        public string Usuario { get; set; }
    }
    public class FrenteClienteSimpleDTO: FrenteClienteDTO 
    {
        public string UnidadCliente { get; set; }
        public string RazonSocial { get; set; }
        public string NumeroContrato { get; set; }
        public string Descripcion { get; set; }
    }
    public class FrenteClienteCompletoDTO : FrenteClienteDTO
    {
        public int CodCliente { get; set; }
    }
}
