using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteCliente;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class FrenteClienteController : ControllerBase
    {
        private readonly IFrenteClienteBusiness frenteClienteBusiness;
        public FrenteClienteController(IFrenteClienteBusiness frenteClienteBusiness)
        {
            this.frenteClienteBusiness = frenteClienteBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<FrenteClienteSimpleDTO>> ListarPor([FromQuery] FrenteClienteConsultaDTO request)
        {
            return frenteClienteBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<FrenteClienteCompletoDTO> ObtenerPorId(int id)
        {
            return frenteClienteBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(FrenteClienteDTO request)
        {
            return frenteClienteBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(FrenteClienteDTO request)
        {
            return frenteClienteBusiness.Actualizar(request);
        }
    }
}
