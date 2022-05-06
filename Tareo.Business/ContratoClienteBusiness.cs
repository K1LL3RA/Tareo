using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CargoRecurso;
using Tareo.Business.Entities.ContratoCliente;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class ContratoClienteBusiness : BaseBusiness, IContratoClienteBusiness
    {
        private readonly IContratoClienteRepository contratoClienteRepository;
        private readonly ICargoRecursoRepository cargoRecursoRepository;
        public ContratoClienteBusiness(IContratoClienteRepository contratoClienteRepository, ICargoRecursoRepository cargoRecursoRepository)
        {
            this.contratoClienteRepository = contratoClienteRepository;
            this.cargoRecursoRepository = cargoRecursoRepository;
        }

        public ResponseDTO<int> Actualizar(ContratoClienteRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = contratoClienteRepository.BeginTransaction();
                response.Respuesta = contratoClienteRepository.Actualizar(BusinessHelper.MapEntity<ContratoClienteDTO, ContratoCliente>(request));
                if (request.CargoRecursos != null)
                {
                    cargoRecursoRepository.BeginTransaction(transaccion);
                    request.CargoRecursos.ToList().ForEach(cargo =>
                    {
                        cargo.CodContratoCliente = request.CodContratoCliente;
                        cargo.UsuarioCreacion = request.UsuarioModificacion;
                        if (cargo.CodCargoRecurso == 0)
                            cargoRecursoRepository.Agregar(BusinessHelper.MapEntity<CargoRecursoDTO, CargoRecurso>(cargo));
                        else
                            cargoRecursoRepository.Actualizar(BusinessHelper.MapEntity<CargoRecursoDTO, CargoRecurso>(cargo));
                    });
                }
                contratoClienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                contratoClienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(ContratoClienteRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = contratoClienteRepository.BeginTransaction();
                response.Respuesta = contratoClienteRepository.Agregar(BusinessHelper.MapEntity<ContratoClienteDTO, ContratoCliente>(request));
                if(request.CargoRecursos != null)
                {
                    cargoRecursoRepository.BeginTransaction(transaccion);
                    request.CargoRecursos.ToList().ForEach(cargo =>
                    {
                        cargo.CodContratoCliente = response.Respuesta;
                        cargo.UsuarioCreacion = request.UsuarioCreacion;
                        cargoRecursoRepository.Agregar(BusinessHelper.MapEntity<CargoRecursoDTO, CargoRecurso>(cargo));
                    });
                }
                contratoClienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                contratoClienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<ContratoClienteSimpleDTO>> ListarPor(ContratoClienteConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<ContratoClienteSimpleDTO>>();
            try
            {
                response.Respuesta = contratoClienteRepository.ListarPor(new ContratoCliente { Cod_Cliente = request.CodCliente, Numero_Contrato = request.NumeroContrato })
                    .Select(x => BusinessHelper.MapEntity<ContratoCliente, ContratoClienteSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<ContratoClienteDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<ContratoClienteDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<ContratoCliente, ContratoClienteDTO>(contratoClienteRepository.ObtenerPorId(id));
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
