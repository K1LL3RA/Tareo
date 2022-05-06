using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.TareoConceptoCotizacion;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class TareoConceptoCotizacionBusiness : BaseBusiness, ITareoConceptoCotizacionBusiness
    {
        private readonly ITareoConceptoCotizacionRepository tareoConceptoCotizacionRepository;
        private readonly ITareoRepository tareoRepository;
        private readonly ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository;
        public TareoConceptoCotizacionBusiness(ITareoConceptoCotizacionRepository tareoConceptoCotizacionRepository, ITareoRepository tareoRepository,
            ICotizacionClienteConceptoRepository cotizacionClienteConceptoRepository)
        {
            this.tareoConceptoCotizacionRepository = tareoConceptoCotizacionRepository;
            this.tareoRepository = tareoRepository;
            this.cotizacionClienteConceptoRepository = cotizacionClienteConceptoRepository;
        }
        public ResponseDTO<int> Actualizar(IEnumerable<TareoConceptoCotizacionDTO> request)
        {
            throw new NotImplementedException();
        }

        public ResponseDTO<int> Agregar(IEnumerable<TareoConceptoCotizacionDTO> request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var tareos = tareoRepository.ListarPor(new DataAccess.Entities.Tareo { Cod_Cotizacion_Cliente = request.First().CodCotizacionCliente });
                var conceptos = cotizacionClienteConceptoRepository.ListarPor(new CotizacionClienteConcepto { Cod_Cotizacion_Cliente = request.First().CodCotizacionCliente });
                List<string> inconsistencias = new();
                //validacion de operacion
                foreach (var act in request)
                {
                    var old = tareos.SingleOrDefault(old => old.Cod_Tareo == act.CodTareo);
                    if (old != null)
                    {
                        if (old.Cod_Valorizacion.HasValue)
                            inconsistencias.Add($"{old.Fecha:dd/MM/yyyy} está valorizado.");
                    }
                    else
                    {
                        inconsistencias.Add($"Id no registrado {act.CodTareo}.");
                    }
                    if (!conceptos.Any(c => c.Cod_Concepto == act.CodConcepto))
                        inconsistencias.Add($"Concepto {act.CodConcepto} inválido.");
                }
                if (inconsistencias.Count == 0)
                {
                    var tareoConceptos = tareoConceptoCotizacionRepository.ListarPor(new TareoConceptoCotizacion { Cod_Cotizacion_Cliente = request.First().CodCotizacionCliente });
                    tareoConceptoCotizacionRepository.BeginTransaction();
                    request.ToList().ForEach(concepto =>
                    {
                        var item = tareoConceptos.SingleOrDefault(act => act.Cod_Tareo == concepto.CodTareo && act.Cod_Concepto == concepto.CodConcepto);
                        if (item == null)
                            tareoConceptoCotizacionRepository.Agregar(BusinessHelper.MapEntity<TareoConceptoCotizacionDTO, TareoConceptoCotizacion>(concepto));
                        else
                        {
                            if(concepto.Cantidad > 0)
                                tareoConceptoCotizacionRepository.Actualizar(BusinessHelper.MapEntity<TareoConceptoCotizacionDTO, TareoConceptoCotizacion>(concepto));
                            else
                                tareoConceptoCotizacionRepository.Eliminar(BusinessHelper.MapEntity<TareoConceptoCotizacionDTO, TareoConceptoCotizacion>(concepto));
                        }
                    });
                    tareoConceptoCotizacionRepository.Commit();
                    response.Header = HeaderOk();
                }
                else
                {
                    response.Header = HeaderInconsistencias(string.Join("| ", inconsistencias));
                }
            }
            catch (Exception ex)
            {
                tareoConceptoCotizacionRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Eliminar(IEnumerable<TareoConceptoCotizacionDTO> request)
        {
            throw new NotImplementedException();
        }

        public ResponseDTO<IEnumerable<TareoConceptoCotizacionDTO>> ListarPor(TareoConceptoCotizacionConsultaDTO request)
        {
            throw new NotImplementedException();
        }
    }
}
