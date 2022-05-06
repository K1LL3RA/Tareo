using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.TipoTareo;

namespace Tareo.Business.Interfaces
{
    public interface ITipoTareoBusiness
    {
        ResponseDTO<IEnumerable<TipoTareoDTO>> ListarPor();
    }
}
