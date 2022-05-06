using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CotizacionCliente;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class CotizacionClienteController : ControllerBase
    {
        private readonly ICotizacionClienteBusiness cotizacionClienteBusiness;
        public CotizacionClienteController(ICotizacionClienteBusiness cotizacionClienteBusiness)
        {
            this.cotizacionClienteBusiness = cotizacionClienteBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<CotizacionClienteSimpleDTO>> ListarPor([FromQuery] CotizacionClienteConsultaDTO request)
        {
            return cotizacionClienteBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<CotizacionClienteDTO> ObtenerPorId(int id)
        {
            return cotizacionClienteBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(CotizacionClienteRegistroDTO request)
        {
            return cotizacionClienteBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(CotizacionClienteRegistroDTO request)
        {
            return cotizacionClienteBusiness.Actualizar(request);
        }
    }
}
