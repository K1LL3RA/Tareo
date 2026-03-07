using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Recurso;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class RecursoBusiness : BaseBusiness, IRecursoBusiness
    {
        private readonly IRecursoRepository recursoRepository;
        public RecursoBusiness(IRecursoRepository recursoRepository)
        {
            this.recursoRepository = recursoRepository;
        }
        public ResponseDTO<int> Actualizar(RecursoDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                response.Respuesta = recursoRepository.Actualizar(BusinessHelper.MapEntity<RecursoDTO, Recurso>(request));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(RecursoDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                response.Respuesta = recursoRepository.Agregar(BusinessHelper.MapEntity<RecursoDTO, Recurso>(request));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<RecursoSimpleDTO>> ListarPor(RecursoConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<RecursoSimpleDTO>>();
            try
            {
                response.Respuesta = recursoRepository.ListarPor(new Recurso { Cod_Tipo_Recurso = request.CodTipoRecurso, Nombres = request.Nombres, Usuario_Creacion = request.Usuario })
                    .Select(x => BusinessHelper.MapEntity<Recurso, RecursoSimpleDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<RecursoDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<RecursoDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<Recurso, RecursoDTO>(recursoRepository.ObtenerPorId(id));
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
