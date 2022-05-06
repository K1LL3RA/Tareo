using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.Infrastructure.Provider
{
    public class ConnectionStringProvider : IConnectionStringProvider
    {
        public string GetConnectionString()
        {
            return AppSettings.GetValue("CadenaConexion:Tareo");
        }
    }
}
