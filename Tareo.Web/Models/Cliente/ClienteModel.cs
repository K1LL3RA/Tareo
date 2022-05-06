using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Cliente
{
    public class ClienteModel: AuditoriaBaseModel
    {
        public string Key { get; set; }
        public int CodCliente { get; set; }
        [Display(Name = "Razón Social")]
        public string RazonSocial { get; set; }
        public string Ruc { get; set; }
    }
}
