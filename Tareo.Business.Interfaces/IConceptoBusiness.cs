using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Concepto;

namespace Tareo.Business.Interfaces
{
    public interface IConceptoBusiness
    {
        ResponseDTO<IEnumerable<ConceptoSimpleDTO>> ListarPor(ConceptoConsultaDTO request);
        ResponseDTO<ConceptoDTO> ObtenerPorId(int id);
        ResponseDTO<int> Agregar(ConceptoDTO request);
        ResponseDTO<int> Actualizar(ConceptoDTO request);
    }
}
