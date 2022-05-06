using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.CotizacionClienteConcepto;

namespace Tareo.Business.Interfaces
{
    public interface ICotizacionClienteConceptoBusiness
    {
        ResponseDTO<IEnumerable<CotizacionClienteConceptoSimpleDTO>> ListarPor(CotizacionClienteConceptoConsultaDTO request);
    }
}
