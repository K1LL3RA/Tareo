using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.TipoTareo;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class TipoTareoController : ControllerBase
    {
        private readonly ITipoTareoBusiness tipoTareoBusiness;
        public TipoTareoController(ITipoTareoBusiness tipoTareoBusiness)
        {
            this.tipoTareoBusiness = tipoTareoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<TipoTareoDTO>> ListarPor()
        {
            return tipoTareoBusiness.ListarPor();
        }
    }
}
