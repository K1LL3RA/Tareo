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
    public class CotizacionClienteRepository : BaseRepository, ICotizacionClienteRepository
    {
        public CotizacionClienteRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(CotizacionCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public void ActualizarMontoFacturado(CotizacionCliente entity)
        {
            using (var cmd = new SqlCommand("Sp_Upd_Cotizacion_Monto_Facturado", GetConnection()))
            {
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("monto_facturado", SqlDbType.Money).Value = entity.Monto_Facturado;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                ExecuteNonQuery(cmd);
            }
        }

        public int Agregar(CotizacionCliente entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(CotizacionCliente entity)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<CotizacionCliente> ListarPor(CotizacionCliente entity)
        {
            List<CotizacionCliente> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cotizacion_Cliente", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.VarChar).Value = entity.FrenteCliente.ContratoCliente.Cod_Cliente;
                    cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.VarChar).Value = entity.FrenteCliente.Cod_Unidad_Cliente;
                    cmd.Parameters.Add("cod_frente_cliente", SqlDbType.VarChar).Value = entity.FrenteCliente.Cod_Frente_Cliente;
                    cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.VarChar).Value = entity.FrenteCliente.Cod_Contrato_Cliente;
                    cmd.Parameters.Add("descripcion", SqlDbType.VarChar).Value = entity.Descripcion;
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new CotizacionCliente
                            {
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Frente_Cliente = DataAccessHelper.ToInt32(odr["Cod_Frente_Cliente"]),
                                Numero = odr["Numero"].ToString(),
                                Descripcion = odr["Descripcion"].ToString(),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Monto_Total = DataAccessHelper.ToDouble(odr["Monto_Total"]),
                                Monto_Usado = DataAccessHelper.ToDoubleNull(odr["Monto_Usado"]),
                                Monto_Facturado = DataAccessHelper.ToDoubleNull(odr["Monto_Facturado"]),
                                Adjunto = odr["Adjunto"].ToString(),
                                FrenteCliente = new FrenteCliente
                                {
                                    Frente_Cliente = odr["Frente_Cliente"].ToString(),
                                    UnidadCliente = new UnidadCliente
                                    {
                                        Unidad_Cliente = odr["Unidad_Cliente"].ToString()
                                    },
                                    ContratoCliente = new ContratoCliente
                                    {
                                        Numero_Contrato = odr["Numero_Contrato"].ToString(),
                                        Descripcion = odr["Descripcion_Contrato"].ToString(),
                                        Cliente = new Cliente
                                        {
                                            Razon_Social = odr["Razon_Social"].ToString()
                                        }
                                    }
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public CotizacionCliente ObtenerPorId(int id)
        {
            CotizacionCliente retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cotizacion_Cliente_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new CotizacionCliente
                            {
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Frente_Cliente = DataAccessHelper.ToInt32(odr["Cod_Frente_Cliente"]),
                                Numero = odr["Numero"].ToString(),
                                Descripcion = odr["Descripcion"].ToString(),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Monto_Total = DataAccessHelper.ToDouble(odr["Monto_Total"]),
                                Monto_Usado = DataAccessHelper.ToDoubleNull(odr["Monto_Usado"]),
                                Monto_Facturado = DataAccessHelper.ToDoubleNull(odr["Monto_Facturado"]),
                                Adjunto = odr["Adjunto"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(CotizacionCliente entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Cotizacion_Cliente", GetConnection()))
            {
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("cod_frente_cliente", SqlDbType.Int).Value = entity.Cod_Frente_Cliente;
                cmd.Parameters.Add("numero", SqlDbType.VarChar).Value = entity.Numero;
                cmd.Parameters.Add("descripcion", SqlDbType.VarChar).Value = entity.Descripcion;
                cmd.Parameters.Add("cod_moneda", SqlDbType.VarChar).Value = entity.Cod_Moneda;
                cmd.Parameters.Add("monto_total", SqlDbType.Money).Value = entity.Monto_Total;
                cmd.Parameters.Add("monto_usado", SqlDbType.Money).Value = entity.Monto_Usado;
                cmd.Parameters.Add("monto_facturado", SqlDbType.Money).Value = entity.Monto_Facturado;
                cmd.Parameters.Add("adjunto", SqlDbType.VarChar).Value = entity.Adjunto;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
