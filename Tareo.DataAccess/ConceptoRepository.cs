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
    public class ConceptoRepository : BaseRepository, IConceptoRepository
    {
        public ConceptoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(Concepto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(Concepto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(Concepto entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Concepto> ListarPor(Concepto entity)
        {
            List<Concepto> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Concepto", cnn))
                {
                    cmd.Parameters.Add("concepto", SqlDbType.VarChar).Value = entity.CONCEPTO;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = (object)entity.Usuario_Creacion ?? DBNull.Value;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new Concepto
                            {
                                Cod_Concepto = DataAccessHelper.ToInt32(odr["Cod_Concepto"]),
                                Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                CONCEPTO = odr["Concepto"].ToString(),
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

        public Concepto ObtenerPorId(int id)
        {
            Concepto retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Concepto_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_concepto", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new Concepto
                            {
                                Cod_Concepto = DataAccessHelper.ToInt32(odr["Cod_Concepto"]),
                                Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                CONCEPTO = odr["Concepto"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(Concepto entity, string operacion)
        {
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Concepto", cnn))
                {
                    cmd.Parameters.Add("cod_concepto", SqlDbType.Int).Value = entity.Cod_Concepto;
                    cmd.Parameters.Add("concepto", SqlDbType.VarChar).Value = entity.CONCEPTO;
                    cmd.Parameters.Add("cod_tipo_recurso", SqlDbType.Int).Value = entity.Cod_Tipo_Recurso;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                    cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                    return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
                }
            }
        }
        #endregion
    }
}
