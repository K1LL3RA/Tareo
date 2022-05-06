using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CotizacionClienteConcepto;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class CotizacionClienteConceptoController : ControllerBase
    {
        private readonly ICotizacionClienteConceptoBusiness cotizacionClienteConceptoBusiness;
        public CotizacionClienteConceptoController(ICotizacionClienteConceptoBusiness cotizacionClienteConceptoBusiness)
        {
            this.cotizacionClienteConceptoBusiness = cotizacionClienteConceptoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<CotizacionClienteConceptoSimpleDTO>> ListarPor([FromQuery]CotizacionClienteConceptoConsultaDTO request)
        {
            return cotizacionClienteConceptoBusiness.ListarPor(request);
        }
    }
}
