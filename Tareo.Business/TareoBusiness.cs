using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.FrenteClienteRecurso;
using Tareo.Business.Entities.Tareo;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class TareoBusiness : BaseBusiness, ITareoBusiness
    {
        private readonly ITareoRepository tareoRepository;
        private readonly ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository;
        private readonly ITareoConceptoCotizacionRepository tareoConceptoCotizacionRepository;
        public TareoBusiness(ITareoRepository tareoRepository, ICotizacionClienteRecursoRepository cotizacionClienteRecursoRepository,
            ITareoConceptoCotizacionRepository tareoConceptoCotizacionRepository)
        {
            this.tareoRepository = tareoRepository;
            this.cotizacionClienteRecursoRepository = cotizacionClienteRecursoRepository;
            this.tareoConceptoCotizacionRepository = tareoConceptoCotizacionRepository;
        }

        public ResponseDTO<int> Actualizar(IEnumerable<TareoDTO> request)
        {
            throw new NotImplementedException();
        }

        public ResponseDTO<int> Agregar(IEnumerable<TareoDTO> request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var tareos = tareoRepository.ListarPor(new DataAccess.Entities.Tareo { Cod_Cotizacion_Cliente = request.First().CodCotizacionCliente });
                List<string> inconsistencias = new();
                //validacion de operacion
                foreach(var @new in request)
                {
                    var old = tareos.SingleOrDefault(old => old.Fecha == @new.Fecha && old.Cod_Recurso == @new.CodRecurso);
                    if(old != null)
                    {
                        if (old.Cod_Valorizacion.HasValue)
                            inconsistencias.Add($"{old.Fecha:dd/MM/yyyy} valorizado.");
                        else if (@new.CodTareo == 0)
                            inconsistencias.Add($"{old.Fecha:dd/MM/yyyy} sin Id.");
                    }
                }
                if (inconsistencias.Count == 0)
                {
                    tareoRepository.BeginTransaction();
                    request.ToList().ForEach(tareo =>
                    {
                        if (tareo.CodTareo == 0)
                            tareoRepository.Agregar(BusinessHelper.MapEntity<TareoDTO, DataAccess.Entities.Tareo>(tareo));
                        else
                        {
                            if (!string.IsNullOrEmpty(tareo.CodTipoTareo))
                                tareoRepository.Actualizar(BusinessHelper.MapEntity<TareoDTO, DataAccess.Entities.Tareo>(tareo));
                            else
                                tareoRepository.Eliminar(BusinessHelper.MapEntity<TareoDTO, DataAccess.Entities.Tareo>(tareo));
                        }
                    });
                    tareoRepository.Commit();
                    response.Header = HeaderOk();
                }
                else
                {
                    response.Header = HeaderInconsistencias(string.Join("| ", inconsistencias));
                }
            }
            catch (Exception ex)
            {
                tareoRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Eliminar(IEnumerable<TareoDTO> request)
        {
            throw new NotImplementedException();
        }

        public ResponseDTO<IEnumerable<TareoRecursoDTO>> ListarPor(TareoConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<TareoRecursoDTO>>();
            try
            {
                //var fechaDesde = DateTime.Parse(request.FechaDesde);
                //var fechaHasta = DateTime.Parse(request.FechaHasta);

                var fechaDesde = DateTime.ParseExact(request.FechaDesde, "dd/MM/yyyy", CultureInfo.InvariantCulture); //DateTime.Parse(request.FechaDesde);
                var fechaHasta = DateTime.ParseExact(request.FechaHasta, "dd/MM/yyyy", CultureInfo.InvariantCulture); //DateTime.Parse(request.FechaHasta);

                var recursos = cotizacionClienteRecursoRepository.ListarPor(new CotizacionClienteRecurso { Cod_Cotizacion_Cliente = request.CodCotizacionCliente })
                    .Select(x => new TareoRecursoDTO { Posicion = x.CargoRecurso.Cargo_Recurso, CodRecurso = x.Cod_Recurso, Nombres = x.Recurso.Nombres }).ToList();
                var tareos = tareoRepository.ListarPor(new DataAccess.Entities.Tareo { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                var conceptos = tareoConceptoCotizacionRepository.ListarPor(new TareoConceptoCotizacion { Cod_Cotizacion_Cliente = request.CodCotizacionCliente });
                recursos.ForEach(recurso =>
                {
                    var tareosRecurso = tareos.Where(x => x.Cod_Recurso == recurso.CodRecurso && x.Fecha >= fechaDesde && x.Fecha <= fechaHasta)
                    .Select(x =>
                    {
                        var data = BusinessHelper.MapEntity<DataAccess.Entities.Tareo, TareoCompletoDTO>(x);
                        data.CantidadConcepto = conceptos.Where(c => c.Cod_Tareo == x.Cod_Tareo).Sum(c => c.Cantidad);
                        return data;
                    }).ToList();
                    for (var fecha = fechaDesde; fecha <= fechaHasta; fecha = fecha.AddDays(1))
                    {
                        if (!tareosRecurso.Any(x => x.Fecha == fecha))
                            tareosRecurso.Add(new TareoCompletoDTO { Fecha = fecha });
                    }
                    recurso.Tareos = tareosRecurso.OrderBy(x => x.Fecha);
                });
                response.Respuesta = recursos;
                response.Header = HeaderOk();
            }
            catch(Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<TareoDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<TareoDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<DataAccess.Entities.Tareo, TareoDTO>(tareoRepository.ObtenerPorId(id));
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
