using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.TareoConceptoCotizacion;

namespace Tareo.Business.Interfaces
{
    public interface ITareoConceptoCotizacionBusiness
    {
        ResponseDTO<IEnumerable<TareoConceptoCotizacionDTO>> ListarPor(TareoConceptoCotizacionConsultaDTO request);
        ResponseDTO<int> Agregar(IEnumerable<TareoConceptoCotizacionDTO> request);
        ResponseDTO<int> Actualizar(IEnumerable<TareoConceptoCotizacionDTO> request);
        ResponseDTO<int> Eliminar(IEnumerable<TareoConceptoCotizacionDTO> request);
    }
}
