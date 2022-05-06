using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models
{
    public class UsuarioModel
    {
        [DisplayName("Contraseña")]
        public string Contrasena { get; set; }
        public string Usuario { get; set; }
        public string UrlDestino { get; set; }
        public string Nombres { get; set; }
    }
}
