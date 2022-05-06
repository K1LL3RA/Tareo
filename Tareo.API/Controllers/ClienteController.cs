using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Cliente;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteBusiness clienteBusiness;
        public ClienteController(IClienteBusiness clienteBusiness)
        {
            this.clienteBusiness = clienteBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<ClienteDTO>> ListarPor([FromQuery]ClienteConsultaDTO request)
        {
            return clienteBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<ClienteDTO> ObtenerPorId(int id)
        {
            return clienteBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(ClienteRegistroDTO request)
        {
            return clienteBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(ClienteRegistroDTO request)
        {
            return clienteBusiness.Actualizar(request);
        }
    }
}
