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
    public class RecursoRepository : BaseRepository, IRecursoRepository
    {
        public RecursoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(Recurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(Recurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(Recurso entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Recurso> ListarPor(Recurso entity)
        {
            List<Recurso> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Recurso", cnn))
                {
                    cmd.Parameters.Add("cod_tipo_recurso", SqlDbType.Int).Value = entity.Cod_Tipo_Recurso;
                    cmd.Parameters.Add("nombres", SqlDbType.VarChar).Value = entity.Nombres;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = (object)entity.Usuario_Creacion ?? DBNull.Value;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new Recurso
                            {
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Recurso_OCA = odr["Cod_Recurso_OCA"].ToString(),
                                Nombres = odr["Nombres"].ToString(),
                                Sueldo = DataAccessHelper.ToDoubleNull(odr["Sueldo"]),
                                Proveedor = odr["Proveedor"].ToString(),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Costo_Diario = DataAccessHelper.ToDoubleNull(odr["Costo_Diario"]),
                                Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                TipoRecurso = new TipoRecurso
                                {
                                    Tipo_Recurso = odr["Tipo_Recurso"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public Recurso ObtenerPorId(int id)
        {
            Recurso retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Recurso_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_recurso", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new Recurso
                            {
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Recurso_OCA = odr["Cod_Recurso_OCA"].ToString(),
                                Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                Nombres = odr["Nombres"].ToString(),
                                Sueldo = DataAccessHelper.ToDoubleNull(odr["Sueldo"]),
                                Proveedor = odr["Proveedor"].ToString(),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Costo_Diario = DataAccessHelper.ToDoubleNull(odr["Costo_Diario"]),
                                Comentarios = odr["Comentarios"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(Recurso entity, string operacion)
        {
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Recurso", cnn))
                {
                    cmd.Parameters.Add("cod_recurso", SqlDbType.Int).Value = entity.Cod_Recurso;
                    cmd.Parameters.Add("cod_recurso_oca", SqlDbType.VarChar).Value = entity.Cod_Recurso_OCA;
                    cmd.Parameters.Add("cod_tipo_recurso", SqlDbType.Int).Value = entity.Cod_Tipo_Recurso;
                    cmd.Parameters.Add("nombres", SqlDbType.VarChar).Value = entity.Nombres;
                    cmd.Parameters.Add("sueldo", SqlDbType.Money).Value = entity.Sueldo;
                    cmd.Parameters.Add("proveedor", SqlDbType.VarChar).Value = entity.Proveedor;
                    cmd.Parameters.Add("cod_moneda", SqlDbType.Char).Value = entity.Cod_Moneda;
                    cmd.Parameters.Add("costo_diario", SqlDbType.Money).Value = entity.Costo_Diario;
                    cmd.Parameters.Add("comentarios", SqlDbType.VarChar).Value = entity.Comentarios;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                    cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                    return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
                }
            }
        }
        #endregion
    }
}
