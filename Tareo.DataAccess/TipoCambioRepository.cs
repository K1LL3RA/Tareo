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
    public class TipoCambioRepository : BaseRepository, ITipoCambioRepository
    {
        public TipoCambioRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public IEnumerable<TipoCambio> ListarPor(TipoCambio entity)
        {
            List<TipoCambio> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Tipo_Cambio", cnn))
                {
                    cmd.Parameters.Add("vigente", SqlDbType.VarChar).Value = entity.Vigente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new TipoCambio
                            {
                                Cod_Tipo_Cambio = DataAccessHelper.ToInt32(odr["Cod_Tipo_Cambio"]),
                                Cod_Moneda_Origen = odr["Cod_Moneda_Origen"].ToString(),
                                Cod_Moneda_Destino = odr["Cod_Moneda_Destino"].ToString(),
                                Precio = DataAccessHelper.ToDouble(odr["Precio"]),
                                Multiplicar = DataAccessHelper.ToBool(odr["Multiplicar"]),
                                Vigente = DataAccessHelper.ToBool(odr["Vigente"]),
                                Fecha_Fin_Vigencia = DataAccessHelper.ToDateTimeNull(odr["Fecha_Fin_Vigencia"]),
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public TipoCambio ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
    }
}
