using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Recurso;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class RecursoController : ControllerBase
    {
        private readonly IRecursoBusiness recursoBusiness;
        public RecursoController(IRecursoBusiness recursoBusiness)
        {
            this.recursoBusiness = recursoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<RecursoSimpleDTO>> ListarPor([FromQuery] RecursoConsultaDTO request)
        {
            return recursoBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<RecursoDTO> ObtenerPorId(int id)
        {
            return recursoBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(RecursoDTO request)
        {
            return recursoBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(RecursoDTO request)
        {
            return recursoBusiness.Actualizar(request);
        }
    }
}
