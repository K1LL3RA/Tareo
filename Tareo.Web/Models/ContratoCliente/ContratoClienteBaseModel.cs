using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.ContratoCliente
{
    public class ContratoClienteBaseModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodContratoCliente { get; set; }
        [Display(Name = "Cliente")]
        public int CodCliente { get; set; }
        [Display(Name = "Número")]
        public string NumeroContrato { get; set; }
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Fecha Inicio")]
        public DateTime FechaInicio { get; set; }
        [Display(Name = "Fecha Término")]
        public DateTime FechaTermino { get; set; }
        [Display(Name = "Moneda")]
        public string CodMoneda { get; set; }
        [Display(Name = "Monto Total")]
        public double MontoTotal { get; set; }
        [Display(Name = "Monto Usado")]
        public double? MontoUsado { get; set; }
        [Display(Name = "Monto Facturado")]
        public double? MontoFacturado { get; set; }
    }
}
