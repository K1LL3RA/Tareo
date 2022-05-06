using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CotizacionCliente;

namespace Tareo.Business.Interfaces
{
    public interface ICotizacionClienteBusiness
    {
        ResponseDTO<IEnumerable<CotizacionClienteSimpleDTO>> ListarPor(CotizacionClienteConsultaDTO request);
        ResponseDTO<CotizacionClienteDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(CotizacionClienteRegistroDTO request);
        ResponseDTO<int> Actualizar(CotizacionClienteRegistroDTO request);
    }
}
