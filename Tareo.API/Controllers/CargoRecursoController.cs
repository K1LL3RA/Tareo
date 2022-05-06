using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CargoRecurso;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class CargoRecursoController : ControllerBase
    {
        private readonly ICargoRecursoBusiness cargoRecursoBusiness;
        public CargoRecursoController(ICargoRecursoBusiness cargoRecursoBusiness)
        {
            this.cargoRecursoBusiness = cargoRecursoBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<CargoRecursoSimpleDTO>> ListarPor([FromQuery]CargoRecursoConsultaDTO request)
        {
            return cargoRecursoBusiness.ListarPor(request);
        }
        [HttpGet("{id}")]
        public ResponseDTO<CargoRecursoDTO> ObtenerPorId(int id)
        {
            return cargoRecursoBusiness.ObtenerPorId(id);
        }
        [HttpPost]
        public ResponseDTO<int> Agregar(CargoRecursoDTO request)
        {
            return cargoRecursoBusiness.Agregar(request);
        }
        [HttpPut]
        public ResponseDTO<int> Actualizar(CargoRecursoDTO request)
        {
            return cargoRecursoBusiness.Actualizar(request);
        }
    }
}
