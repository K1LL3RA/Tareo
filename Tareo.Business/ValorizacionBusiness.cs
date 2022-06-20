using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Tareo;
using Tareo.Business.Entities.TareoConceptoCotizacion;
using Tareo.Business.Entities.Valorizacion;
using Tareo.Business.Entities.ValorizacionAdjunto;
using Tareo.Business.Entities.ValorizacionConceptoCotizacion;
using Tareo.Business.Entities.Vistas;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Entities.Vistas;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class ValorizacionBusiness : BaseBusiness, IValorizacionBusiness
    {
        private readonly IValorizacionRepository valorizacionRepository;
        private readonly ITareoRepository tareoRepository;
        private readonly IContratoClienteRepository contratoClienteRepository;
        private readonly IFrenteClienteRepository frenteClienteRepository;
        private readonly ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository;
        private readonly ITipoCambioRepository tipoCambioRepository;
        private readonly ICotizacionClienteRepository cotizacionClienteRepository;
        private readonly ITareoConceptoCotizacionRepository tareoConceptoCotizacionRepository;
        private readonly ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository;
        private readonly IValorizacionConceptoCotizacionRepository valorizacionConceptoCotizacionRepository;
        private readonly IValorizacionAdjuntoRepository valorizacionAdjuntoRepository;
        public ValorizacionBusiness(IValorizacionRepository valorizacionRepository, ITareoRepository tareoRepository, 
            IContratoClienteRepository contratoClienteRepository, IFrenteClienteRepository frenteClienteRepository,
            ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository, ITipoCambioRepository tipoCambioRepository,
            ICotizacionClienteRepository cotizacionClienteRepository, ITareoConceptoCotizacionRepository tareoConceptoCotizacionRepository,
            ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository, IValorizacionConceptoCotizacionRepository valorizacionConceptoCotizacionRepository,
            IValorizacionAdjuntoRepository valorizacionAdjuntoRepository)
        {
            this.valorizacionRepository = valorizacionRepository;
            this.tareoRepository = tareoRepository;
            this.contratoClienteRepository = contratoClienteRepository;
            this.frenteClienteRepository = frenteClienteRepository;
            this.cotizacionClienteRecursoRepository = cotizacionClienteRecursoRepository;
            this.tipoCambioRepository = tipoCambioRepository;
            this.cotizacionClienteRepository = cotizacionClienteRepository;
            this.tareoConceptoCotizacionRepository = tareoConceptoCotizacionRepository;
            this.cotizacionClienteConceptoRepository = cotizacionClienteConceptoRepository;
            this.valorizacionConceptoCotizacionRepository = valorizacionConceptoCotizacionRepository;
            this.valorizacionAdjuntoRepository = valorizacionAdjuntoRepository;
        }
        public ResponseDTO<int> Actualizar(ValorizacionRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var old = valorizacionRepository.ObtenerPorId(request.CodValorizacion);
                if (!string.IsNullOrEmpty(old.Numero_Factura) && string.IsNullOrEmpty(request.NumeroFactura))
                    throw new Exception($"La el número de factura de la valorización [{request.CodValorizacion}] no puede ser null");
                var transacion = valorizacionRepository.BeginTransaction();
                valorizacionRepository.Actualizar(BusinessHelper.MapEntity<ValorizacionDTO, Valorizacion>(request));
                if(string.IsNullOrEmpty(old.Numero_Factura) && !string.IsNullOrEmpty(request.NumeroFactura))
                {
                    cotizacionClienteRepository.BeginTransaction(transacion);
                    cotizacionClienteRepository.ActualizarMontoFacturado(new CotizacionCliente
                    {
                        Cod_Cotizacion_Cliente = old.Cod_Cotizacion_Cliente,
                        Monto_Facturado = old.Monto_Total,
                        Usuario_Modificacion = request.UsuarioModificacion
                    });
                }
                if(request.Adjuntos != null)
                {
                    valorizacionAdjuntoRepository.BeginTransaction(transacion);
                    request.Adjuntos.ToList().ForEach(x =>
                    {
                        x.CodValorizacion = request.CodValorizacion;
                        x.UsuarioCreacion = request.UsuarioModificacion;
                        if (x.CodValorizacionAdjunto == 0)
                            valorizacionAdjuntoRepository.Agregar(BusinessHelper.MapEntity<ValorizacionAdjuntoDTO, ValorizacionAdjunto>(x));
                        else
                            valorizacionAdjuntoRepository.Actualizar(BusinessHelper.MapEntity<ValorizacionAdjuntoDTO, ValorizacionAdjunto>(x));
                    });
                }
                valorizacionRepository.Commit();
                response.Header = HeaderOk();
            }
            catch(Exception ex)
            {
                valorizacionRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(ValorizacionRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var cotizacion = cotizacionClienteRepository.ObtenerPorId(request.CodCotizacionCliente);
                var recursos = cotizacionClienteRecursoRepository.ListarPor(new CotizacionClienteRecurso { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var tareosLocal = tareoRepository.ListarPor(new DataAccess.Entities.Tareo { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var conceptosManuales = tareoConceptoCotizacionRepository.ListarPor(new TareoConceptoCotizacion { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var conceptosTareo = cotizacionClienteConceptoRepository.ListarPor(new CotizacionClienteConcepto { Cod_Cotizacion_Cliente = request.CodCotizacionCliente }).Where(x=> x.Vigente);
                var tiposCambio = tipoCambioRepository.ListarPor(new TipoCambio { Vigente = true });
                var inconsistencias = ValidarIncosistencias(request.Tareos, tareosLocal);

                double montoBaseUtilidad = 0;

                if (!inconsistencias.Any())
                {
                    //calculamos el monto total
                    var codigoRecursos = request.Tareos.Select(x => x.CodRecurso).Distinct();
                    var diasValorizados = 0;
                    var conceptosCotizacion = new List<TareoConceptoCotizacionDTO>();
                    codigoRecursos.ToList().ForEach(x =>
                    {
                        var valorizacion = ObtenerValorizacionPorRecurso(recursos.Single(r => r.Cod_Recurso == x), request.Tareos, tareosLocal, conceptosManuales, conceptosTareo, cotizacion.Cod_Moneda);
                        conceptosCotizacion.AddRange(valorizacion.ConceptoCotizacion);
                        diasValorizados = valorizacion.DiasValorizados;
                        request.MontoTotal += valorizacion.MontoTareo + valorizacion.MontoConceptoTareo + valorizacion.MontoConceptoManual;
                        request.CodMoneda = valorizacion.CodMoneda;

                        montoBaseUtilidad += valorizacion.MontoTareo + valorizacion.MontoConceptoTareo + valorizacion.MontoConceptoManual;
                    });
                    //conceptos de valorizacion
                    if (request.Conceptos != null)
                    {
                        //var diasMes = 30;
                        //if (request.FechaInicio.Month == 2 || request.FechaTermino.Month == 2)
                        //    diasMes = 28;
                        request.Conceptos.ToList().ForEach(x =>
                        {
                            var precio = conceptosTareo.Single(ct => ct.Cod_Concepto == x.CodConcepto);
                            x.MontoTotal = x.Cantidad * precio.Precio;
                            //x.MontoTotal = diasValorizados * x.Cantidad * precio.Precio / (precio.Cod_Tipo_Precio == Constantes.TipoPrecio.DIARIO ? 1 : diasMes);
                            request.MontoTotal += x.MontoTotal.Value;
                        });
                    }

                    //validamos el saldo del contrato
                    if ((cotizacion.Monto_Total - (cotizacion.Monto_Usado ?? 0)) >= request.MontoTotal)
                    {
                        
                        var contrato = contratoClienteRepository.ObtenerPorId(frenteClienteRepository.ObtenerPorId(cotizacion.Cod_Frente_Cliente).Cod_Contrato_Cliente);
                        request.CodCentroCosto = contrato.Cod_Centro_Costo;
                        var transaccion = valorizacionRepository.BeginTransaction();
                        
                        //Calcular utilidad
                        request.Utilidad = montoBaseUtilidad * 0.155;

                        var codValorizacion = valorizacionRepository.Agregar(BusinessHelper.MapEntity<ValorizacionDTO, Valorizacion>(request));

                        //conceptos de valorizacion
                        if(request.Conceptos != null)
                        {
                            valorizacionConceptoCotizacionRepository.BeginTransaction(transaccion);
                            request.Conceptos.ToList().ForEach(x =>
                            {
                                x.CodValorizacion = codValorizacion;
                                x.CodCotizacionCliente = request.CodCotizacionCliente;
                                x.UsuarioCreacion = request.UsuarioCreacion;
                                valorizacionConceptoCotizacionRepository.Agregar(BusinessHelper.MapEntity<ValorizacionConceptoCotizacionDTO, ValorizacionConceptoCotizacion>(x));
                            });
                        }
                        conceptosTareo = conceptosTareo.Where(x => x.Cod_Tipo_Concepto.Trim() == Constantes.TipoConcepto.TAREO_AUTOMATICO);
                        tareoRepository.BeginTransaction(transaccion);
                        tareoConceptoCotizacionRepository.BeginTransaction(transaccion);
                        request.Tareos.ToList().ForEach(tareo =>
                        {
                            tareo.CodValorizacion = codValorizacion;
                            tareo.UsuarioModificacion = request.UsuarioCreacion;
                            if (!tareo.MontoTotal.HasValue)
                                tareo.MontoTotal = 0; //no facturables
                            tareoRepository.ActualizarValorizacion(BusinessHelper.MapEntity<TareoDTO, DataAccess.Entities.Tareo>(tareo));
                            //tareos automaticos segun el tipo de recurso
                            //conceptosTareo.Where(c=> c.Concepto.Cod_Tipo_Recurso == recursos.Single(r=> r.Cod_Recurso == tareo.CodRecurso).Recurso.Cod_Tipo_Recurso).ToList().ForEach(concepto =>
                            //{
                            //    tareoConceptoCotizacionRepository.Agregar(new TareoConceptoCotizacion
                            //    {
                            //        Cantidad = 1,
                            //        Cod_Concepto = concepto.Cod_Concepto,
                            //        Cod_Cotizacion_Cliente = request.CodCotizacionCliente,
                            //        Cod_Tareo = tareo.CodTareo,
                            //        Usuario_Creacion = request.UsuarioCreacion
                            //    });
                            //});
                        });
                        conceptosCotizacion.ForEach(concepto =>
                        {
                            if (concepto.CodCotizacionCliente == 0)
                            {
                                tareoConceptoCotizacionRepository.Agregar(new TareoConceptoCotizacion
                                {
                                    Cantidad = concepto.Cantidad,
                                    Cod_Concepto = concepto.CodConcepto,
                                    Cod_Cotizacion_Cliente = request.CodCotizacionCliente,
                                    Cod_Tareo = concepto.CodTareo,
                                    Monto_Total = concepto.MontoTotal,
                                    Usuario_Creacion = request.UsuarioCreacion
                                });
                            }
                            else
                            {
                                concepto.UsuarioModificacion = request.UsuarioCreacion;
                                tareoConceptoCotizacionRepository.Actualizar(BusinessHelper.MapEntity<TareoConceptoCotizacionDTO, TareoConceptoCotizacion>(concepto));
                            }
                        });
                        valorizacionRepository.Commit();
                        response.Header = HeaderOk();
                    }
                    else
                    {
                        response.Header = HeaderInconsistencias($"El saldo del contrato ({cotizacion.Monto_Total - (cotizacion.Monto_Usado ?? 0)}) es menor al monto de la valoración ({request.MontoTotal}).");
                    }
                }
                else
                {
                    response.Header = HeaderInconsistencias(string.Join("| ", inconsistencias));
                }
            }
            catch (Exception ex)
            {
                valorizacionRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Eliminar(ValorizacionDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var old = valorizacionRepository.ObtenerPorId(request.CodValorizacion);
                if (!string.IsNullOrEmpty(old.Numero_Factura) && string.IsNullOrEmpty(request.NumeroFactura))
                    throw new Exception($"La el número de factura de la valorización [{request.CodValorizacion}] no puede ser null");
                var transacion = valorizacionRepository.BeginTransaction();
                valorizacionRepository.Actualizar(BusinessHelper.MapEntity<ValorizacionDTO, Valorizacion>(request));
                if (string.IsNullOrEmpty(old.Numero_Factura) && !string.IsNullOrEmpty(request.NumeroFactura))
                {
                    cotizacionClienteRepository.BeginTransaction(transacion);
                    cotizacionClienteRepository.ActualizarMontoFacturado(new CotizacionCliente
                    {
                        Cod_Cotizacion_Cliente = old.Cod_Cotizacion_Cliente,
                        Monto_Facturado = old.Monto_Total,
                        Usuario_Modificacion = request.UsuarioModificacion
                    });
                }
                valorizacionRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                valorizacionRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<ValorizacionSimpleDTO>> ListarPor(ValorizacionConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<ValorizacionSimpleDTO>>();
            try
            {
                response.Respuesta = valorizacionRepository.ListarPor(new Valorizacion
                {
                    Fecha_Inicio = Convert.ToDateTime(request.FechaInicio),
                    Fecha_Termino = Convert.ToDateTime(request.FechaTermino),
                    Cod_Cotizacion_Cliente = request.CodCotizacionCliente,
                    CotizacionCliente = new CotizacionCliente
                    {
                        FrenteCliente = new FrenteCliente
                        {
                            Cod_Frente_Cliente = request.CodFrenteCliente,
                            Cod_Unidad_Cliente = request.CodUnidadCliente,
                            UnidadCliente = new UnidadCliente
                            {
                                Cod_Cliente = request.CodCliente
                            }
                        }
                    }
                }).Select(x => BusinessHelper.MapEntity<Valorizacion, ValorizacionSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
        public ResponseDTO<IEnumerable<VConceptoValorizacionDTO>> ListarConceptosFacturados(int id)
        {
            var response = new ResponseDTO<IEnumerable<VConceptoValorizacionDTO>>();
            try
            {
                response.Respuesta = valorizacionRepository.ListarConceptosFacturados(id)
                    .Select(x => BusinessHelper.MapEntity<VConceptoValorizacion, VConceptoValorizacionDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
        public ResponseDTO<ValorizacionDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<ValorizacionDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<Valorizacion, ValorizacionDTO>(valorizacionRepository.ObtenerPorId(id));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
        public ResponseDTO<PreValorizacionDTO> PreAgregar(ValorizacionRegistroDTO request)
        {
            var response = new ResponseDTO<PreValorizacionDTO>();
            try
            {
                List<ValorizacionRecursoDTO> valorizaciones = new();
                var cotizacion = cotizacionClienteRepository.ObtenerPorId(request.CodCotizacionCliente);
                var recursos = cotizacionClienteRecursoRepository.ListarPor(new CotizacionClienteRecurso { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var tareosLocal = tareoRepository.ListarPor(new DataAccess.Entities.Tareo { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var conceptosManuales = tareoConceptoCotizacionRepository.ListarPor(new TareoConceptoCotizacion { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var conceptosTareo = cotizacionClienteConceptoRepository.ListarPor(new CotizacionClienteConcepto { Cod_Cotizacion_Cliente = request.CodCotizacionCliente }).Where(x=> x.Vigente);
                //var contrato = contratoClienteRepository.ObtenerPorId(cotizacion.Cod_Contrato_Cliente);
                var tiposCambio = tipoCambioRepository.ListarPor(new TipoCambio { Vigente = true });
                var inconsistencias = ValidarIncosistencias(request.Tareos, tareosLocal);
                if (!inconsistencias.Any())
                {
                    var codigoRecursos = request.Tareos.Select(x => x.CodRecurso).Distinct();
                    codigoRecursos.ToList().ForEach(x =>
                    {
                        valorizaciones.Add(ObtenerValorizacionPorRecurso(recursos.Single(r => r.Cod_Recurso == x), request.Tareos, tareosLocal, conceptosManuales, conceptosTareo, cotizacion.Cod_Moneda));
                    });
                    response.Respuesta = new PreValorizacionDTO
                    {
                        MontoTotal = valorizaciones.Sum(x => x.MontoTareo + x.MontoConceptoTareo + x.MontoConceptoManual),
                        SaldoContrato = cotizacion.Monto_Total - (cotizacion.Monto_Usado ?? 0),
                        ValorizacionRecursos = valorizaciones,
                        FechaInicio = request.Tareos.Min(x => x.Fecha),
                        FechaTermino = request.Tareos.Max(x => x.Fecha),
                    };
                    response.Respuesta.Periodo = response.Respuesta.FechaInicio.ToString("MMM-yyyy");
                    response.Header = HeaderOk();
                }
                else
                {
                    response.Header = HeaderInconsistencias(string.Join("| ", inconsistencias));
                }
            }
            catch(Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
        #region "Metodos Privados de Registro de Valoracion"
        private IEnumerable<string> ValidarIncosistencias(IEnumerable<TareoDTO> tareosUsuario, IEnumerable<DataAccess.Entities.Tareo> tareosLocal)
        {
            List<string> retval = new();
            foreach (var tareo in tareosUsuario)
            {
                if (tareo.CodTareo == 0)
                    retval.Add($"{tareo.Fecha:dd/MM/yyyy} sin tareo.");
                else
                {
                    var item = tareosLocal.SingleOrDefault(t => t.Fecha == tareo.Fecha && t.Cod_Recurso == tareo.CodRecurso);
                    if (item != null)
                    {
                        if (item.Cod_Valorizacion.HasValue)
                            retval.Add($"{item.Fecha:dd/MM/yyyy} valorizado.");
                        else
                            tareo.CodTareo = item.Cod_Tareo; // prevenir edicion modo dev en el navegador
                    }
                    else
                        retval.Add($"{tareo.Fecha:dd/MM/yyyy} no registrado.");
                }
            }
            return retval;
        }
        private ValorizacionRecursoDTO ObtenerValorizacionPorRecurso(CotizacionClienteRecurso recurso, IEnumerable<TareoDTO> tareosUsuario, IEnumerable<DataAccess.Entities.Tareo> tareosLocal, IEnumerable<TareoConceptoCotizacion> conceptosManuales, IEnumerable<CotizacionClienteConcepto> conceptos, string codMoneda)
        {
            int diasFacturables = 0, diasValorizados = 0, diasMes = 30;
            double montoTareo = 0, montoConceptoManual = 0, montoConceptoTareo = 0;
            var conceptosCotizacion = new List<TareoConceptoCotizacionDTO>();
            //calculamos los dias facturables y no facturables
            tareosUsuario.Where(t => t.CodRecurso == recurso.Cod_Recurso).ToList().ForEach(t =>
            {
                diasValorizados++;
                if (t.Fecha.Month == 2)
                    diasMes = 28;
                //se busca en la bd para prevenir edicion modo dev en el navegador
                if (tareosLocal.Single(dbt => dbt.Cod_Tareo == t.CodTareo).Facturable)
                {
                    t.MontoTotal = recurso.Precio / (recurso.Cod_Tipo_Precio == Constantes.TipoPrecio.DIARIO || recurso.Cod_Tipo_Precio == Constantes.TipoPrecio.UNITARIO ? 1 : diasMes);
                    montoTareo += t.MontoTotal.Value;
                    diasFacturables++;
                }
                //conceptos manuales - dias valorizados
                conceptosManuales.Where(cm => cm.Cod_Tareo == t.CodTareo).ToList().ForEach(cm =>
                {
                    var precio = conceptos.Single(c => c.Cod_Concepto == cm.Cod_Concepto);
                    var conceptoTareo = new TareoConceptoCotizacionDTO
                    {
                        CodConcepto = cm.Cod_Concepto,
                        Cantidad = cm.Cantidad,
                        CodCotizacionCliente = cm.Cod_Cotizacion_Cliente,
                        CodTareo = cm.Cod_Tareo,
                        MontoTotal = cm.Cantidad * precio.Precio / (precio.Cod_Tipo_Precio == null || precio.Cod_Tipo_Precio == Constantes.TipoPrecio.DIARIO || precio.Cod_Tipo_Precio == Constantes.TipoPrecio.UNITARIO ? 1 : diasMes)
                    };
                    montoConceptoManual += conceptoTareo.MontoTotal.Value;
                    conceptosCotizacion.Add(conceptoTareo);
                });
                //conceptos automaticos - dias valorizados
                conceptos.Where(x => x.Cod_Tipo_Concepto.Trim() == Constantes.TipoConcepto.TAREO_AUTOMATICO && x.Concepto.Cod_Tipo_Recurso == recurso.Recurso.Cod_Tipo_Recurso).ToList().ForEach(x =>
                {
                    var conceptoTareo = new TareoConceptoCotizacionDTO
                    {
                        Cantidad = 1,
                        CodTareo = t.CodTareo,
                        CodConcepto = x.Cod_Concepto,
                        MontoTotal = x.Precio / (x.Cod_Tipo_Precio == Constantes.TipoPrecio.DIARIO || x.Cod_Tipo_Precio == Constantes.TipoPrecio.UNITARIO ? 1 : diasMes)
                    };
                    montoConceptoTareo += conceptoTareo.MontoTotal.Value;
                    conceptosCotizacion.Add(conceptoTareo);
                });
            });
            return new ValorizacionRecursoDTO
            {
                Nombres = recurso.Recurso.Nombres,
                CodMoneda = codMoneda,
                CodRecurso = recurso.Cod_Recurso,
                DiasFacturables = diasFacturables,
                DiasValorizados = diasValorizados,
                MontoTareo = montoTareo,
                MontoConceptoTareo = montoConceptoTareo,
                MontoConceptoManual = montoConceptoManual,
                CargoRecurso = recurso.CargoRecurso.Cargo_Recurso,
                ConceptoCotizacion = conceptosCotizacion
            };
        }
        #endregion
    }
}
