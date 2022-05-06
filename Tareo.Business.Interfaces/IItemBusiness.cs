using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Item;

namespace Tareo.Business.Interfaces
{
    public interface IItemBusiness
    {
        ResponseDTO<IEnumerable<ItemDTO>> ListarPorTipo(string tipo, object filtro);
    }
}
