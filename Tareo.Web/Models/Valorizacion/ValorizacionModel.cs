using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Valorizacion
{
    public class ValorizacionModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodContratoCliente { get; set; }
        public int CodValorizacion { get; set; }
        public int CodCentro_Costo { get; set; }
        public string Periodo { get; set; }
        [Display( Name = "Fecha Inicio")]
        public DateTime FechaInicio { get; set; }
        [Display(Name = "Fecha Término")]
        public DateTime FechaTermino { get; set; }
        public string CodMoneda { get; set; }
        [Display(Name = "Monto Total")]
        public double MontoTotal { get; set; }
        [Display(Name = "Número Hes")]
        public string NumeroHes { get; set; }
        [Display(Name = "Número Factura")]
        public string NumeroFactura { get; set; }
    }
}
