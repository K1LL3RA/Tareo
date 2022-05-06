using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Concepto;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class ConceptoController : ControllerBase
    {
        private readonly IConceptoBusiness conceptoBusiness;
        public ConceptoController(IConceptoBusiness conceptoBusiness)
        {
            this.conceptoBusiness = conceptoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<ConceptoSimpleDTO>> ListarPor([FromQuery]ConceptoConsultaDTO request)
        {
            return conceptoBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<ConceptoDTO> ObtenerPorId(int id)
        {
            return conceptoBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(ConceptoDTO request)
        {
            return conceptoBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(ConceptoDTO request)
        {
            return conceptoBusiness.Actualizar(request);
        }
    }
}
