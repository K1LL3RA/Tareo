using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.ValorizacionAdjunto
{
    public class ValorizacionAdjuntoViewModel: ValorizacionAdjuntoModel
    {
        public IFormFile FileAdjunto { get; set; }
    }
}
