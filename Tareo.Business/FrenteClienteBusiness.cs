using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteCliente;
using Tareo.Business.Entities.FrenteClienteRecurso;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class FrenteClienteBusiness : BaseBusiness, IFrenteClienteBusiness
    {
        private readonly IFrenteClienteRepository frenteClienteRepository;
        private readonly ICotizacionClienteRecursoRepository frenteClienteRecursoRepository;
        public FrenteClienteBusiness(IFrenteClienteRepository frenteClienteRepository, ICotizacionClienteRecursoRepository frenteClienteRecursoRepository)
        {
            this.frenteClienteRepository = frenteClienteRepository;
            this.frenteClienteRecursoRepository = frenteClienteRecursoRepository;
        }

        public ResponseDTO<int> Actualizar(FrenteClienteDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = frenteClienteRepository.BeginTransaction();
                response.Respuesta = frenteClienteRepository.Actualizar(BusinessHelper.MapEntity<FrenteClienteDTO, FrenteCliente>(request));
                frenteClienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                frenteClienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(FrenteClienteDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = frenteClienteRepository.BeginTransaction();
                response.Respuesta = frenteClienteRepository.Agregar(BusinessHelper.MapEntity<FrenteClienteDTO, FrenteCliente>(request));
                frenteClienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                frenteClienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<FrenteClienteSimpleDTO>> ListarPor(FrenteClienteConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<FrenteClienteSimpleDTO>>();
            try
            {
                response.Respuesta = frenteClienteRepository.ListarPor(new FrenteCliente
                {
                    Frente_Cliente = request.FrenteCliente,
                    Usuario_Creacion = request.Usuario,
                    Cod_Unidad_Cliente = request.CodUnidadCliente,
                    ContratoCliente = new ContratoCliente
                    {
                        Numero_Contrato = request.NumeroContrato,
                        Cod_Cliente = request.CodCliente
                    }
                }).Select(x => BusinessHelper.MapEntity<FrenteCliente, FrenteClienteSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<FrenteClienteCompletoDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<FrenteClienteCompletoDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<FrenteCliente, FrenteClienteCompletoDTO>(frenteClienteRepository.ObtenerPorId(id));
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
