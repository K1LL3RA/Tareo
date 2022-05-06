using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Tareo;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class TareoController : ControllerBase
    {
        private readonly ILogger<TareoController> _logger;
        private readonly ITareoBusiness tareoBusiness;
        public TareoController(ILogger<TareoController> logger, ITareoBusiness tareoBusiness)
        {
            _logger = logger;
            this.tareoBusiness = tareoBusiness;
        }

        [HttpGet]
        public ResponseDTO<IEnumerable<TareoRecursoDTO>> ListarPor([FromQuery]TareoConsultaDTO request)
        {
            return tareoBusiness.ListarPor(request);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(IEnumerable<TareoDTO> request)
        {
            return tareoBusiness.Agregar(request);
        }
    }
    
}
