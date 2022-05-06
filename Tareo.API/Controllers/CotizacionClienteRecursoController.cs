using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteClienteRecurso;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class CotizacionClienteRecursoController : ControllerBase
    {
        private readonly ICotizacionClienteRecursoBusiness cotizacionClienteRecursoBusiness;
        public CotizacionClienteRecursoController(ICotizacionClienteRecursoBusiness cotizacionClienteRecursoBusiness)
        {
            this.cotizacionClienteRecursoBusiness = cotizacionClienteRecursoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<CotizacionClienteRecursoSimpleDTO>> ListarPor([FromQuery] CotizacionClienteRecursoCosultaDTO request)
        {
            return cotizacionClienteRecursoBusiness.ListarPor(request);
        }
        [HttpGet]
        [Route("Asignados")]
        public ResponseDTO<IEnumerable<CotizacionClienteRecursoAsignadoDTO>> ListarRecursosAsignados([FromQuery] CotizacionClienteRecursoAsignadoCosultaDTO request)
        {
            return cotizacionClienteRecursoBusiness.ListarRecursosAsignados(request);
        }
    }
}
