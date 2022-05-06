using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CotizacionCliente;
using Tareo.Business.Entities.CotizacionClienteConcepto;
using Tareo.Business.Entities.FrenteClienteRecurso;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class CotizacionClienteBusiness : BaseBusiness, ICotizacionClienteBusiness
    {
        private readonly ICotizacionClienteRepository cotizacionClienteRepository;
        private readonly ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository;
        private readonly ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository;
        public CotizacionClienteBusiness(ICotizacionClienteRepository cotizacionClienteRepository, ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository,
            ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository)
        {
            this.cotizacionClienteRepository = cotizacionClienteRepository;
            this.cotizacionClienteRecursoRepository = cotizacionClienteRecursoRepository;
            this.cotizacionClienteConceptoRepository = cotizacionClienteConceptoRepository;
        }
        public ResponseDTO<int> Actualizar(CotizacionClienteRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = cotizacionClienteRepository.BeginTransaction();
                response.Respuesta = cotizacionClienteRepository.Actualizar(BusinessHelper.MapEntity<CotizacionClienteDTO, CotizacionCliente>(request));
                if (request.Recursos != null)
                {
                    cotizacionClienteRecursoRepository.BeginTransaction(transaccion);
                    request.Recursos.ToList().ForEach(recurso =>
                    {
                        recurso.UsuarioModificacion = request.UsuarioModificacion;
                        if (recurso.CodCotizacionCliente == 0)
                        {
                            recurso.CodCotizacionCliente = request.CodCotizacionCliente;
                            cotizacionClienteRecursoRepository.Agregar(BusinessHelper.MapEntity<CotizacionClienteRecursoDTO, CotizacionClienteRecurso>(recurso));
                        }
                        else if (recurso.Vigente)
                            cotizacionClienteRecursoRepository.Actualizar(BusinessHelper.MapEntity<CotizacionClienteRecursoDTO, CotizacionClienteRecurso>(recurso));
                        else
                            cotizacionClienteRecursoRepository.Eliminar(BusinessHelper.MapEntity<CotizacionClienteRecursoDTO, CotizacionClienteRecurso>(recurso));
                    });
                }
                if (request.Conceptos != null)
                {
                    cotizacionClienteConceptoRepository.BeginTransaction(transaccion);
                    request.Conceptos.ToList().ForEach(concepto =>
                    {
                        concepto.UsuarioModificacion = request.UsuarioModificacion;
                        if (concepto.CodCotizacionCliente == 0)
                        {
                            concepto.CodCotizacionCliente = request.CodCotizacionCliente;
                            cotizacionClienteConceptoRepository.Agregar(BusinessHelper.MapEntity<CotizacionClienteConceptoDTO, CotizacionClienteConcepto>(concepto));
                        }
                        else if (concepto.Vigente)
                            cotizacionClienteConceptoRepository.Actualizar(BusinessHelper.MapEntity<CotizacionClienteConceptoDTO, CotizacionClienteConcepto>(concepto));
                        else
                            cotizacionClienteConceptoRepository.Eliminar(BusinessHelper.MapEntity<CotizacionClienteConceptoDTO, CotizacionClienteConcepto>(concepto));
                    });
                }
                cotizacionClienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                cotizacionClienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(CotizacionClienteRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = cotizacionClienteRepository.BeginTransaction();
                response.Respuesta = cotizacionClienteRepository.Agregar(BusinessHelper.MapEntity<CotizacionClienteDTO, CotizacionCliente>(request));
                if (request.Recursos != null)
                {
                    cotizacionClienteRecursoRepository.BeginTransaction(transaccion);
                    request.Recursos.ToList().ForEach(recurso =>
                    {
                        recurso.CodCotizacionCliente = response.Respuesta;
                        recurso.UsuarioCreacion = request.UsuarioCreacion;
                        cotizacionClienteRecursoRepository.Agregar(BusinessHelper.MapEntity<CotizacionClienteRecursoDTO, CotizacionClienteRecurso>(recurso));
                    });
                }
                if (request.Conceptos != null)
                {
                    cotizacionClienteConceptoRepository.BeginTransaction(transaccion);
                    request.Conceptos.ToList().ForEach(concepto =>
                    {
                        concepto.CodCotizacionCliente = response.Respuesta;
                        concepto.UsuarioCreacion = request.UsuarioCreacion;
                        cotizacionClienteConceptoRepository.Agregar(BusinessHelper.MapEntity<CotizacionClienteConceptoDTO, CotizacionClienteConcepto>(concepto));
                    });
                }
                cotizacionClienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                cotizacionClienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<CotizacionClienteSimpleDTO>> ListarPor(CotizacionClienteConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<CotizacionClienteSimpleDTO>>();
            try
            {
                response.Respuesta = cotizacionClienteRepository.ListarPor(new CotizacionCliente
                {

                    Usuario_Creacion = request.Usuario,
                    Descripcion = request.Descripcion,
                    FrenteCliente = new FrenteCliente
                    {
                        Cod_Frente_Cliente = request.CodFrenteCliente,
                        Cod_Unidad_Cliente = request.CodUnidadCliente,
                        Cod_Contrato_Cliente = request.CodContratoCliente,
                        ContratoCliente = new ContratoCliente
                        {
                            Cod_Cliente = request.CodCliente
                        }
                    }
                }).Select(x => {
                    var data = BusinessHelper.MapEntity<CotizacionCliente, CotizacionClienteSimpleDTO>(x);
                    data.Contrato = x.FrenteCliente.Cod_Contrato_Cliente + " - " + x.FrenteCliente.ContratoCliente.Descripcion;
                    return data;
                });
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<CotizacionClienteDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<CotizacionClienteDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<CotizacionCliente, CotizacionClienteDTO>(cotizacionClienteRepository.ObtenerPorId(id));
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
