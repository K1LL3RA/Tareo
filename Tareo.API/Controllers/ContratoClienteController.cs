using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.ContratoCliente;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class ContratoClienteController : ControllerBase
    {
        private readonly IContratoClienteBusiness contratoClienteBusiness;
        public ContratoClienteController(IContratoClienteBusiness contratoClienteBusiness)
        {
            this.contratoClienteBusiness = contratoClienteBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<ContratoClienteSimpleDTO>> ListarPor([FromQuery]ContratoClienteConsultaDTO request)
        {
            return contratoClienteBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<ContratoClienteDTO> ObtenerPorId(int id)
        {
            return contratoClienteBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(ContratoClienteRegistroDTO request)
        {
            return contratoClienteBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(ContratoClienteRegistroDTO request)
        {
            return contratoClienteBusiness.Actualizar(request);
        }
    }
}
