using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CargoRecurso;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class CargoRecursoBusiness : BaseBusiness, ICargoRecursoBusiness
    {
        private readonly ICargoRecursoRepository cargoRecursoRepository;
        public CargoRecursoBusiness(ICargoRecursoRepository cargoRecursoRepository)
        {
            this.cargoRecursoRepository = cargoRecursoRepository;
        }
        public ResponseDTO<int> Actualizar(CargoRecursoDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                response.Respuesta = cargoRecursoRepository.Actualizar(BusinessHelper.MapEntity<CargoRecursoDTO, CargoRecurso>(request));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(CargoRecursoDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                response.Respuesta = cargoRecursoRepository.Agregar(BusinessHelper.MapEntity<CargoRecursoDTO, CargoRecurso>(request));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<CargoRecursoSimpleDTO>> ListarPor(CargoRecursoConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<CargoRecursoSimpleDTO>>();
            try
            {
                response.Respuesta = cargoRecursoRepository.ListarPor(new CargoRecurso { Cod_Contrato_Cliente = request.CodContratoCliente })
                    .Select(x => BusinessHelper.MapEntity<CargoRecurso, CargoRecursoSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<CargoRecursoDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<CargoRecursoDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<CargoRecurso, CargoRecursoDTO>(cargoRecursoRepository.ObtenerPorId(id));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
    }
}
