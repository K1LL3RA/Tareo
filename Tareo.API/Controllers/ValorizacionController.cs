using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Valorizacion;
using Tareo.Business.Entities.Vistas;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class ValorizacionController : ControllerBase
    {
        private readonly IValorizacionBusiness valorizacionBusiness;
        public ValorizacionController(IValorizacionBusiness valorizacionBusiness)
        {
            this.valorizacionBusiness = valorizacionBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<ValorizacionSimpleDTO>> ListarPor([FromQuery]ValorizacionConsultaDTO request)
        {
            return valorizacionBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<ValorizacionDTO> ObtenerPorId(int id)
        {
            return valorizacionBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(ValorizacionRegistroDTO request)
        {
            return valorizacionBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(ValorizacionRegistroDTO request)
        {
            return valorizacionBusiness.Actualizar(request);
        }
        [HttpDelete]
        public ResponseDTO<int> Eliminar(ValorizacionRegistroDTO request)
        {
            return valorizacionBusiness.Eliminar(request);
        }
        [HttpPost]
        [Route("PreRegistro")]
        public ResponseDTO<PreValorizacionDTO> PreAgregar(ValorizacionRegistroDTO request)
        {
            return valorizacionBusiness.PreAgregar(request);
        }
        [HttpGet]
        [Route("ConceptosFacturados/{id}")]
        public ResponseDTO<IEnumerable<VConceptoValorizacionDTO>> ListarConceptosFacturados(int id)
        {
            return valorizacionBusiness.ListarConceptosFacturados(id);
        }
    }
}
