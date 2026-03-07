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
    public class ClienteRepository : BaseRepository, IClienteRepository
    {
        public ClienteRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(Cliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(Cliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(Cliente entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Cliente> ListarPor(Cliente entity)
        {
            List<Cliente> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cliente", cnn))
                {
                    cmd.Parameters.Add("ruc", SqlDbType.VarChar).Value = entity.Ruc;
                    cmd.Parameters.Add("razon_social", SqlDbType.VarChar).Value = entity.Razon_Social;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = (object)entity.Usuario_Creacion ?? DBNull.Value;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new Cliente
                            {
                                Cod_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cliente"]),
                                Razon_Social = odr["Razon_Social"].ToString(),
                                Ruc = odr["Ruc"].ToString()
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public Cliente ObtenerPorId(int id)
        {
            Cliente retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cliente_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new Cliente
                            {
                                Cod_Cliente = DataAccessHelper.ToInt32(odr["cod_cliente"]),
                                Razon_Social = odr["Razon_Social"].ToString(),
                                Ruc = odr["Ruc"].ToString()

                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(Cliente entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Cliente", GetConnection()))
            {
                cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.Cod_Cliente;
                cmd.Parameters.Add("razon_social", SqlDbType.VarChar).Value = entity.Razon_Social;
                cmd.Parameters.Add("ruc", SqlDbType.VarChar).Value = entity.Ruc;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
