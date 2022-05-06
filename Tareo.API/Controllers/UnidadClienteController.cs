using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.UnidadCliente;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class UnidadClienteController : ControllerBase
    {
        private readonly IUnidadClienteBusiness unidadClienteBusiness;
        public UnidadClienteController(IUnidadClienteBusiness unidadClienteBusiness)
        {
            this.unidadClienteBusiness = unidadClienteBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<UnidadClienteDTO>> ListarPor([FromQuery]UnidadClienteConsultaDTO request)
        {
            return unidadClienteBusiness.ListarPor(request);
        }
    }
}
