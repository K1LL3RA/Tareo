using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Base;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Entities.Vistas;
using Tareo.DataAccess.Interfaces.Reporte;
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess.Reporte
{
    public class ReporteValorizacionRepository : BaseRepository, IReporteValorizacionRepository
    {
        public ReporteValorizacionRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public IEnumerable<VReporteValorizacionRecurso> ListarRecursos(Valorizacion entity)
        {
            List<VReporteValorizacionRecurso> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Reporte_Valorizacion", cnn))
                {
                    cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new VReporteValorizacionRecurso
                            {
                                Cod_Agrupador_Tipo_Concepto = DataAccessHelper.ToInt32(odr["Cod_Agrupador_Tipo_Concepto"]),
                                Agrupador_Tipo_Concepto = odr["Agrupador_Tipo_Concepto"].ToString(),
                                Concepto = odr["Concepto"].ToString(),
                                Tipo_Precio = odr["Tipo_Precio"].ToString(),
                                Cantidad_Meses = DataAccessHelper.ToInt32Null(odr["Cantidad_Meses"]),
                                Cod_Tipo_Precio = DataAccessHelper.ToInt32(odr["Cod_Tipo_Precio"]),
                                Precio = DataAccessHelper.ToDouble(odr["Precio"]),
                                Dias_Facturados_Anterior = DataAccessHelper.ToInt32(odr["dias_facturados_anterior"]),
                                Monto_Facturado_Anterior = DataAccessHelper.ToDouble(odr["monto_facturado_anterior"]),
                                Dias_Facturados_Actual = DataAccessHelper.ToInt32(odr["dias_facturados_actual"]),
                                Monto_Facturado_Actual = DataAccessHelper.ToDouble(odr["monto_facturado_actual"]),
                                Dias_Facturados_Total = DataAccessHelper.ToInt32(odr["dias_facturados_total"]),
                                Monto_Facturado_Total = DataAccessHelper.ToDouble(odr["monto_facturado_total"])
                            });
                        }
                    }
                }
            }
            return retval;
        }
    }
}
