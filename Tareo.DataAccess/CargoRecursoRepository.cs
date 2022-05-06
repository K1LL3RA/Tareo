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
    public class CargoRecursoRepository : BaseRepository, ICargoRecursoRepository
    {
        public CargoRecursoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(CargoRecurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(CargoRecurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(CargoRecurso entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CargoRecurso> ListarPor(CargoRecurso entity)
        {
            List<CargoRecurso> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cargo_Recurso", cnn))
                {
                    cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = entity.Cod_Contrato_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new CargoRecurso
                            {
                                Cod_Cargo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Cargo_Recurso"]),
                                Cod_Contrato_Cliente = DataAccessHelper.ToInt32(odr["Cod_Contrato_Cliente"]),
                                Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                Cargo_Recurso = odr["Cargo_Recurso"].ToString(),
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

        public CargoRecurso ObtenerPorId(int id)
        {
            CargoRecurso retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cargo_Recurso_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_cargo_recurso", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new CargoRecurso
                            {
                                Cod_Cargo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Cargo_Recurso"]),
                                Cod_Contrato_Cliente = DataAccessHelper.ToInt32(odr["Cod_Contrato_Cliente"]),
                                Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                Cargo_Recurso = odr["Cargo_Recurso"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(CargoRecurso entity, string operacion)
        {
            //using (var cnn = GetConnection())
            //{
                using (var cmd = new SqlCommand("Sp_Cargo_Recurso", GetConnection()))
                {
                    cmd.Parameters.Add("cod_cargo_recurso", SqlDbType.Int).Value = entity.Cod_Cargo_Recurso;
                    cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = entity.Cod_Contrato_Cliente;
                cmd.Parameters.Add("cod_tipo_recurso", SqlDbType.Int).Value = entity.Cod_Tipo_Recurso;
                cmd.Parameters.Add("cargo_recurso", SqlDbType.VarChar).Value = entity.Cargo_Recurso;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                    cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                    return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
                }
            //}
        }
        #endregion
    }
}
