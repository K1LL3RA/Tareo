using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.ValorizacionAdjunto;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class ValorizacionAdjuntoController : ControllerBase
    {
        private readonly IValorizacionAdjuntoBusiness valorizacionAdjuntoBusiness;
        public ValorizacionAdjuntoController(IValorizacionAdjuntoBusiness valorizacionAdjuntoBusiness)
        {
            this.valorizacionAdjuntoBusiness = valorizacionAdjuntoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<ValorizacionAdjuntoDTO>> ListarPor([FromQuery]ValorizacionAdjuntoConsultaDTO request)
        {
            return valorizacionAdjuntoBusiness.ListarPor(request);
        }
    }
}
