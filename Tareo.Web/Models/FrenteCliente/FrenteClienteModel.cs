using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.FrenteCliente
{
    public class FrenteClienteModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodFrenteCliente { get; set; }
        [Display(Name = "Unidad")]
        public int CodUnidadCliente { get; set; }
        [Display(Name = "Contrato")]
        public int CodContratoCliente { get; set; }
        [Display(Name= "Frente")]
        public string FrenteCliente { get; set; }
    }
}
