using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities;

namespace Tareo.DataAccess.Interfaces
{
    public interface IItemRepository
    {
        IEnumerable<Item> ListarPorTipo(string tipo, object filtro);
    }
}
