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
    public class UnidadClienteRepository : BaseRepository, IUnidadClienteRepository
    {
        public UnidadClienteRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(UnidadCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(UnidadCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(UnidadCliente entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<UnidadCliente> ListarPor(UnidadCliente entity)
        {
            List<UnidadCliente> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Unidad_Cliente", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.Cod_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new UnidadCliente
                            {
                                Cod_Unidad_Cliente = DataAccessHelper.ToInt32(odr["Cod_Unidad_Cliente"]),
                                Cod_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cliente"]),
                                Unidad_Cliente = odr["Unidad_Cliente"].ToString()
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public UnidadCliente ObtenerPorId(int id)
        {
            UnidadCliente retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Unidad_Cliente_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new UnidadCliente
                            {
                                Cod_Unidad_Cliente = DataAccessHelper.ToInt32(odr["Cod_Unidad_Cliente"]),
                                Cod_Cliente = DataAccessHelper.ToInt32(odr["cod_cliente"]),
                                Unidad_Cliente = odr["Unidad_Cliente"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(UnidadCliente entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Unidad_Cliente", GetConnection()))
            {
                cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.Int).Value = entity.Cod_Unidad_Cliente;
                cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.Cod_Cliente;
                cmd.Parameters.Add("unidad_cliente", SqlDbType.VarChar).Value = entity.Unidad_Cliente;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
