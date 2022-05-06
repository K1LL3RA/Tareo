using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Base;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class TareoRepository : BaseRepository, ITareoRepository
    {
        public TareoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(Entities.Tareo entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public void ActualizarValorizacion(Entities.Tareo entity)
        {
            using (var cmd = new SqlCommand("Sp_Upd_Tareo_Valorizacion", GetConnection()))
            {
                cmd.Parameters.Add("cod_tareo", SqlDbType.Int).Value = entity.Cod_Tareo;
                cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("monto_total", SqlDbType.Money).Value = entity.Monto_Total;
                ExecuteNonQuery(cmd);
            }
        }

        public int Agregar(Entities.Tareo entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(Entities.Tareo entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<Entities.Tareo> ListarPor(Entities.Tareo entity)
        {
            List<Entities.Tareo> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Tareo", cnn))
                {
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.VarChar).Value = entity.Cod_Cotizacion_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new Entities.Tareo
                            {
                                Cod_Tareo = DataAccessHelper.ToInt32(odr["Cod_Tareo"]),
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Valorizacion = DataAccessHelper.ToInt32Null(odr["Cod_Valorizacion"]),
                                Cod_Tipo_Tareo = odr["Cod_Tipo_Tareo"].ToString(),
                                Fecha = DataAccessHelper.ToDateTime(odr["Fecha"]),
                                Facturable = DataAccessHelper.ToBool(odr["Facturable"])
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public Entities.Tareo ObtenerPorId(int id)
        {
            Entities.Tareo retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Tareo_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_tareo", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new Entities.Tareo
                            {
                                Cod_Tareo = DataAccessHelper.ToInt32(odr["Cod_Tareo"]),
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Valorizacion = DataAccessHelper.ToInt32Null(odr["Cod_Valorizacion"]),
                                Cod_Tipo_Tareo = odr["Cod_Tipo_Tareo"].ToString(),
                                Fecha = DataAccessHelper.ToDateTime(odr["Fecha"]),
                                Facturable = DataAccessHelper.ToBool(odr["Facturable"])
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(Entities.Tareo entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Tareo", GetConnection()))
            {
                cmd.Parameters.Add("cod_tareo", SqlDbType.Int).Value = entity.Cod_Tareo;
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("cod_recurso", SqlDbType.Int).Value = entity.Cod_Recurso;
                cmd.Parameters.Add("cod_tipo_tareo", SqlDbType.VarChar).Value = entity.Cod_Tipo_Tareo;
                cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
                cmd.Parameters.Add("fecha", SqlDbType.Date).Value = entity.Fecha;
                cmd.Parameters.Add("facturable", SqlDbType.Bit).Value = entity.Facturable;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
