using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Valorizacion;
using Tareo.Business.Entities.Vistas;

namespace Tareo.Business.Interfaces
{
    public interface IValorizacionBusiness
    {
        ResponseDTO<IEnumerable<ValorizacionSimpleDTO>> ListarPor(ValorizacionConsultaDTO request);
        ResponseDTO<ValorizacionDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(ValorizacionRegistroDTO request);
        ResponseDTO<int> Actualizar(ValorizacionRegistroDTO request);
        ResponseDTO<int> Eliminar(ValorizacionDTO request);
        ResponseDTO<PreValorizacionDTO> PreAgregar(ValorizacionRegistroDTO request);
        ResponseDTO<IEnumerable<VConceptoValorizacionDTO>> ListarConceptosFacturados(int id);
    }
}
