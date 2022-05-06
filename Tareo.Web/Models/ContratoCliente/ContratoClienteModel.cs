using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.ContratoCliente
{
    public class ContratoClienteModel: ContratoClienteBaseModel
    {
        
        [Display(Name = "Centro Costo")]
        public int CodCentroCosto { get; set; }
        [Display(Name = "Nombre Sponsor")]
        public string Sponsor { get; set; }
        [Display(Name = "Nombre Jefe Proyecto")]
        public string JefeProyecto { get; set; }
    }
}
