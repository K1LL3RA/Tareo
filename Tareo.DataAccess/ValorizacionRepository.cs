using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Base;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Entities.Vistas;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class ValorizacionRepository : BaseRepository, IValorizacionRepository
    {
        public ValorizacionRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(Valorizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(Valorizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(Valorizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<VConceptoValorizacion> ListarConceptosFacturados(int id)
        {
            List<VConceptoValorizacion> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Valorizacion_Conceptos_Facturados", cnn))
                {
                    cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new VConceptoValorizacion
                            {
                                Agrupador = DataAccessHelper.ToInt32(odr["Agrudador"]),
                                Cantidad = DataAccessHelper.ToInt32(odr["Cantidad"]),
                                Monto_Facturado = DataAccessHelper.ToDouble(odr["monto_facturado"]),
                                Concepto = odr["Concepto"].ToString(),
                                Tipo_Concepto = odr["Tipo_Concepto"].ToString()
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public IEnumerable<Valorizacion> ListarPor(Valorizacion entity)
        {
            List<Valorizacion> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Valorizacion", cnn))
                {
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = entity.CotizacionCliente.FrenteCliente.UnidadCliente.Cod_Cliente;
                    cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.Int).Value = entity.CotizacionCliente.FrenteCliente.Cod_Unidad_Cliente;
                    cmd.Parameters.Add("cod_frente_cliente", SqlDbType.Int).Value = entity.CotizacionCliente.Cod_Frente_Cliente;
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                    cmd.Parameters.Add("fecha_inicio", SqlDbType.Date).Value = entity.Fecha_Inicio;
                    cmd.Parameters.Add("fecha_termino", SqlDbType.Date).Value = entity.Fecha_Termino;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new Valorizacion
                            {
                                Cod_Valorizacion = DataAccessHelper.ToInt32(odr["Cod_Valorizacion"]),
                                Cod_Centro_Costo = DataAccessHelper.ToInt32(odr["Cod_Centro_Costo"]),
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Periodo = odr["Periodo"].ToString(),
                                Fecha_Inicio = DataAccessHelper.ToDateTime(odr["Fecha_Inicio"]),
                                Fecha_Termino = DataAccessHelper.ToDateTime(odr["Fecha_Termino"]),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Monto_Total = DataAccessHelper.ToDouble(odr["Monto_Total"]),
                                Numero_Hes = odr["Numero_Hes"].ToString(),
                                Numero_Factura = odr["Numero_Factura"].ToString(),
                                CotizacionCliente = new CotizacionCliente
                                {
                                    Numero = odr["Numero"].ToString(),
                                    Descripcion = odr["Descripcion"].ToString(),
                                    FrenteCliente = new FrenteCliente
                                    {
                                        Frente_Cliente = odr["Frente_Cliente"].ToString(),
                                        UnidadCliente = new UnidadCliente
                                        {
                                            Unidad_Cliente = odr["Unidad_Cliente"].ToString()
                                        }
                                        //ContratoCliente = new ContratoCliente
                                        //{
                                        //    Numero_Contrato = odr["Numero_Contrato"].ToString(),
                                        //}
                                    }
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public Valorizacion ObtenerPorId(int id)
        {
            Valorizacion retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Valorizacion_X_Cod", cnn))
                {
                    cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = id;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new Valorizacion
                            {
                                Cod_Valorizacion = DataAccessHelper.ToInt32(odr["Cod_Valorizacion"]),
                                Cod_Centro_Costo = DataAccessHelper.ToInt32(odr["Cod_Centro_Costo"]),
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Periodo = odr["Periodo"].ToString(),
                                Fecha_Inicio = DataAccessHelper.ToDateTime(odr["Fecha_Inicio"]),
                                Fecha_Termino = DataAccessHelper.ToDateTime(odr["Fecha_Termino"]),
                                Cod_Moneda = odr["Cod_Moneda"].ToString(),
                                Monto_Total = DataAccessHelper.ToDouble(odr["Monto_Total"]),
                                Numero_Hes = odr["Numero_Hes"].ToString(),
                                Numero_Factura = odr["Numero_Factura"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(Valorizacion entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Valorizacion", GetConnection()))
            {
                cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("cod_centro_costo", SqlDbType.Int).Value = entity.Cod_Centro_Costo;
                cmd.Parameters.Add("periodo", SqlDbType.VarChar).Value = entity.Periodo;
                cmd.Parameters.Add("fecha_inicio", SqlDbType.Date).Value = entity.Fecha_Inicio;
                cmd.Parameters.Add("fecha_termino", SqlDbType.Date).Value = entity.Fecha_Termino;
                cmd.Parameters.Add("cod_moneda", SqlDbType.Char).Value = entity.Cod_Moneda;
                cmd.Parameters.Add("monto_total", SqlDbType.Money).Value = entity.Monto_Total;
                cmd.Parameters.Add("utilidad", SqlDbType.Money).Value = entity.Utilidad;
                cmd.Parameters.Add("numero_hes", SqlDbType.VarChar).Value = entity.Numero_Hes;
                cmd.Parameters.Add("numero_factura", SqlDbType.VarChar).Value = entity.Numero_Factura;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
