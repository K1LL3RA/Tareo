using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.ValorizacionAdjunto;

namespace Tareo.Business.Interfaces
{
    public interface IValorizacionAdjuntoBusiness
    {
        ResponseDTO<IEnumerable<ValorizacionAdjuntoDTO>> ListarPor(ValorizacionAdjuntoConsultaDTO request);
    }
}
