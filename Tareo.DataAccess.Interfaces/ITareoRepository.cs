using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Interfaces.Base;
using Entity = Tareo.DataAccess.Entities;

namespace Tareo.DataAccess.Interfaces
{
    public interface ITareoRepository : ITransaccionRepository<Entity.Tareo, int>
    {
        void ActualizarValorizacion(Entity.Tareo entity);
    }
}
