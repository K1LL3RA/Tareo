using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Infrastructure.Interfaces.Provider
{
    public interface IConnectionStringProvider
    {
        string GetConnectionString();
    }
}
