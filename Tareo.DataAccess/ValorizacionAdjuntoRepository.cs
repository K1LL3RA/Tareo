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
using Tareo.Infrastructure;
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class ValorizacionAdjuntoRepository : BaseRepository, IValorizacionAdjuntoRepository
    {
        public ValorizacionAdjuntoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(ValorizacionAdjunto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(ValorizacionAdjunto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(ValorizacionAdjunto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<ValorizacionAdjunto> ListarPor(ValorizacionAdjunto entity)
        {
            List<ValorizacionAdjunto> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Valorizacion_Adjunto", cnn))
                {
                    cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new ValorizacionAdjunto
                            {
                                Cod_Valorizacion_Adjunto = DataAccessHelper.ToInt32(odr["Cod_Valorizacion_Adjunto"]),
                                Cod_Valorizacion = DataAccessHelper.ToInt32(odr["Cod_Valorizacion"]),
                                Tipo_Adjunto = odr["Tipo_Adjunto"].ToString(),
                                Descripcion = odr["Descripcion"].ToString(),
                                Ruta = odr["Ruta"].ToString()
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public ValorizacionAdjunto ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(ValorizacionAdjunto entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Valorizacion_Adjunto", GetConnection()))
            {
                cmd.Parameters.Add("cod_valorizacion_adjunto", SqlDbType.Int).Value = entity.Cod_Valorizacion_Adjunto;
                cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
                cmd.Parameters.Add("tipo_adjunto", SqlDbType.VarChar).Value = entity.Tipo_Adjunto;
                cmd.Parameters.Add("descripcion", SqlDbType.VarChar).Value = entity.Descripcion;
                cmd.Parameters.Add("ruta", SqlDbType.VarChar).Value = entity.Ruta;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
