using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Base;
using Tareo.DataAccess.Entities.Reporte;
using Tareo.DataAccess.Entities.Vistas;
using Tareo.DataAccess.Interfaces.Reporte;
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess.Reporte
{
    public class ReporteTareoRepository : BaseRepository, IReporteTareoRepository
    {
        public ReporteTareoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public IEnumerable<VReporteTareo> ListarTareos(FiltroReporteTareo entity)
        {
            List<VReporteTareo> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Reporte_Tareo", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.Cod_Cliente;
                    cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.Int).Value = entity.Cod_Unidad_Cliente;
                    cmd.Parameters.Add("cod_frente_cliente", SqlDbType.Int).Value = entity.Cod_Frente_Cliente;
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                    cmd.Parameters.Add("cod_tipo_recurso", SqlDbType.Int).Value = entity.Cod_Tipo_Recurso;
                    cmd.Parameters.Add("fecha_inicio", SqlDbType.Date).Value = entity.Fecha_Inicio;
                    cmd.Parameters.Add("fecha_termino", SqlDbType.Date).Value = entity.Fecha_Termino;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new VReporteTareo
                            {
                                Fecha = DataAccessHelper.ToDateTime(odr["Fecha"]),
                                Cod_Tipo_Tareo = odr["Cod_Tipo_Tareo"].ToString(),
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Valorizacion = DataAccessHelper.ToInt32(odr["Cod_Valorizacion"]),
                                Facturable = DataAccessHelper.ToBool(odr["Facturable"]),
                                Cargo_Recurso = odr["Cargo_Recurso"].ToString(),
                                Nombres = odr["Nombres"].ToString(),
                                Frente_Cliente = odr["Frente_Cliente"].ToString(),
                                Unidad_Cliente = odr["Unidad_Cliente"].ToString(),
                                Cod_Frente_Cliente = DataAccessHelper.ToInt32(odr["Cod_Frente_Cliente"]),
                                Cod_Unidad_Cliente = DataAccessHelper.ToInt32(odr["Cod_Unidad_Cliente"])
                            });
                        }
                    }
                }
            }
            return retval;
        }
    }
}
