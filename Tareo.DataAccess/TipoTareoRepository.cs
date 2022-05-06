using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Base;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class TipoTareoRepository : BaseRepository, ITipoTareoRepository
    {
        public TipoTareoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public IEnumerable<TipoTareo> ListarPor(TipoTareo entity)
        {
            List<TipoTareo> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Tipo_Tareo", cnn))
                {
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new TipoTareo
                            {
                                Cod_Tipo_Tareo = odr["Cod_Tipo_Tareo"].ToString(),
                                Tipo_Tareo = odr["Tipo_Tareo"].ToString(),
                                Facturable = DataAccessHelper.ToBool(odr["Facturable"])
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public TipoTareo ObtenerPorId(string id)
        {
            throw new NotImplementedException();
        }
    }
}
