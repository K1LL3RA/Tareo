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
    public class ContratoClienteRepository : BaseRepository, IContratoClienteRepository
    {
        public ContratoClienteRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(ContratoCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(ContratoCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(ContratoCliente entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ContratoCliente> ListarPor(ContratoCliente entity)
        {
            List<ContratoCliente> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Contrato_Cliente", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.Cod_Cliente;
                    cmd.Parameters.Add("numero_contraro", SqlDbType.VarChar).Value = entity.Numero_Contrato;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new ContratoCliente
                            {
                                Cod_Contrato_Cliente = DataAccessHelper.ToInt32(odr["Cod_Contrato_Cliente"]),
                                Cod_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cliente"]),
                                Numero_Contrato = odr["Numero_Contrato"].ToString(),
                                Descripcion = odr["Descripcion"].ToString(),
                                Fecha_Inicio = DataAccessHelper.ToDateTime(odr["Fecha_Inicio"]),
                                Fecha_Termino = DataAccessHelper.ToDateTime(odr["Fecha_Termino"]),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Monto_Total = DataAccessHelper.ToDouble(odr["Monto_Total"]),
                                Monto_Usado = DataAccessHelper.ToDouble(odr["Monto_Usado"]),
                                Monto_Facturado = DataAccessHelper.ToDouble(odr["Monto_Facturado"]),
                                CentroCosto = new CentroCosto
                                {
                                    Centro_Costo = odr["Centro_Costo"].ToString()
                                },
                                Cliente = new Cliente
                                {
                                    Razon_Social = odr["Razon_Social"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public ContratoCliente ObtenerPorId(int id)
        {
            ContratoCliente retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Contrato_Cliente_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new ContratoCliente
                            {
                                Cod_Contrato_Cliente = DataAccessHelper.ToInt32(odr["Cod_Contrato_Cliente"]),
                                Cod_Cliente = DataAccessHelper.ToInt32(odr["cod_cliente"]),
                                Cod_Centro_Costo = DataAccessHelper.ToInt32(odr["Cod_Centro_Costo"]),
                                Numero_Contrato = odr["Numero_Contrato"].ToString(),
                                Descripcion = odr["Descripcion"].ToString(),
                                Fecha_Inicio = DataAccessHelper.ToDateTime(odr["Fecha_Inicio"]),
                                Fecha_Termino = DataAccessHelper.ToDateTime(odr["Fecha_Termino"]),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Monto_Total = DataAccessHelper.ToDouble(odr["Monto_Total"]),
                                Monto_Usado = DataAccessHelper.ToDouble(odr["Monto_Usado"]),
                                Monto_Facturado = DataAccessHelper.ToDouble(odr["Monto_Facturado"]),
                                Sponsor = odr["Sponsor"].ToString(),
                                Jefe_Proyecto = odr["Jefe_Proyecto"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(ContratoCliente entity, string operacion)
        {
            //using (var cnn = GetConnection())
            //{
                using (var cmd = new SqlCommand("Sp_Contrato_Cliente", GetConnection()))
                {
                    cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = entity.Cod_Contrato_Cliente;
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.Cod_Cliente;
                    cmd.Parameters.Add("cod_centro_costo", SqlDbType.Int).Value = entity.Cod_Centro_Costo;
                    cmd.Parameters.Add("numero_contrato", SqlDbType.VarChar).Value = entity.Numero_Contrato;
                    cmd.Parameters.Add("descripcion", SqlDbType.VarChar).Value = entity.Descripcion;
                    cmd.Parameters.Add("fecha_inicio", SqlDbType.Date).Value = entity.Fecha_Inicio;
                    cmd.Parameters.Add("fecha_termino", SqlDbType.Date).Value = entity.Fecha_Termino;
                    cmd.Parameters.Add("cod_moneda", SqlDbType.VarChar).Value = entity.Cod_Moneda;
                    cmd.Parameters.Add("monto_total", SqlDbType.Money).Value = entity.Monto_Total;
                    cmd.Parameters.Add("monto_usado", SqlDbType.Money).Value = entity.Monto_Usado;
                    cmd.Parameters.Add("monto_facturado", SqlDbType.Money).Value = entity.Monto_Facturado;
                    cmd.Parameters.Add("sponsor", SqlDbType.VarChar).Value = entity.Sponsor;
                    cmd.Parameters.Add("jefe_proyecto", SqlDbType.VarChar).Value = entity.Jefe_Proyecto;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                    cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                    return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
                }
            //}
        }
        #endregion
    }
}
