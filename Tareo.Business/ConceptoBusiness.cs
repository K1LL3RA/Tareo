using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Concepto;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class ConceptoBusiness : BaseBusiness, IConceptoBusiness
    {
        private readonly IConceptoRepository conceptoRepository;
        public ConceptoBusiness(IConceptoRepository conceptoRepository)
        {
            this.conceptoRepository = conceptoRepository;
        }
        public ResponseDTO<int> Actualizar(ConceptoDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                response.Respuesta = conceptoRepository.Actualizar(BusinessHelper.MapEntity<ConceptoDTO, Concepto>(request));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(ConceptoDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                response.Respuesta = conceptoRepository.Agregar(BusinessHelper.MapEntity<ConceptoDTO, Concepto>(request));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<ConceptoSimpleDTO>> ListarPor(ConceptoConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<ConceptoSimpleDTO>>();
            try
            {
                response.Respuesta = conceptoRepository.ListarPor(new Concepto
                {
                    CONCEPTO = request.Concepto,
                    Usuario_Creacion = request.Usuario
                }).Select(x => BusinessHelper.MapEntity<Concepto, ConceptoSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<ConceptoDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<ConceptoDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<Concepto, ConceptoDTO>(conceptoRepository.ObtenerPorId(id));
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
