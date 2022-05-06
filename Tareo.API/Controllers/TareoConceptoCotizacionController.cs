using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.TareoConceptoCotizacion;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class TareoConceptoCotizacionController : ControllerBase
    {
        private readonly ITareoConceptoCotizacionBusiness tareoConceptoCotizacionBusiness;
        public TareoConceptoCotizacionController(ITareoConceptoCotizacionBusiness tareoConceptoCotizacionBusiness)
        {
            this.tareoConceptoCotizacionBusiness = tareoConceptoCotizacionBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<TareoConceptoCotizacionDTO>> ListarPor([FromQuery]TareoConceptoCotizacionConsultaDTO request)
        {
            return tareoConceptoCotizacionBusiness.ListarPor(request);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(IEnumerable<TareoConceptoCotizacionDTO> request)
        {
            return tareoConceptoCotizacionBusiness.Agregar(request);
        }
    }
}
