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
    public class FrenteClienteRepository : BaseRepository, IFrenteClienteRepository
    {
        public FrenteClienteRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(FrenteCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(FrenteCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(FrenteCliente entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<FrenteCliente> ListarPor(FrenteCliente entity)
        {
            List<FrenteCliente> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Frente_Cliente", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.VarChar).Value = entity.ContratoCliente.Cod_Cliente;
                    cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.VarChar).Value = entity.Cod_Unidad_Cliente;
                    cmd.Parameters.Add("numero_contrato", SqlDbType.VarChar).Value = entity.ContratoCliente.Numero_Contrato;
                    cmd.Parameters.Add("frente_cliente", SqlDbType.VarChar).Value = entity.Frente_Cliente;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new FrenteCliente
                            {
                                Cod_Frente_Cliente = DataAccessHelper.ToInt32(odr["Cod_Frente_Cliente"]),
                                Cod_Unidad_Cliente = DataAccessHelper.ToInt32(odr["Cod_Unidad_Cliente"]),
                                Cod_Contrato_Cliente = DataAccessHelper.ToInt32(odr["Cod_Contrato_Cliente"]),
                                Frente_Cliente = odr["Frente_Cliente"].ToString(),
                                UnidadCliente= new UnidadCliente
                                {
                                    Unidad_Cliente = odr["Unidad_Cliente"].ToString()
                                },
                                ContratoCliente = new ContratoCliente
                                {
                                    Numero_Contrato = odr["Numero_Contrato"].ToString(),
                                    Descripcion = odr["Descripcion"].ToString(),
                                    Cliente = new Cliente
                                    {
                                        Razon_Social = odr["Razon_Social"].ToString()
                                    }
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public FrenteCliente ObtenerPorId(int id)
        {
            FrenteCliente retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Frente_Cliente_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_frente_cliente", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new FrenteCliente
                            {
                                Cod_Frente_Cliente = DataAccessHelper.ToInt32(odr["Cod_Frente_Cliente"]),
                                Cod_Unidad_Cliente = DataAccessHelper.ToInt32(odr["Cod_Unidad_Cliente"]),
                                Cod_Contrato_Cliente = DataAccessHelper.ToInt32(odr["Cod_Contrato_Cliente"]),
                                Frente_Cliente = odr["Frente_Cliente"].ToString(),
                                UnidadCliente = new UnidadCliente
                                {
                                    Cod_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cliente"]),
                                }
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(FrenteCliente entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Frente_Cliente", GetConnection()))
            {
                cmd.Parameters.Add("cod_frente_cliente", SqlDbType.Int).Value = entity.Cod_Frente_Cliente;
                cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.Int).Value = entity.Cod_Unidad_Cliente;
                cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = entity.Cod_Contrato_Cliente;
                cmd.Parameters.Add("frente_cliente", SqlDbType.VarChar).Value = entity.Frente_Cliente;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
