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
    public class CotizacionClienteConceptoRepository : BaseRepository, ICotizacionClienteConceptoRepository
    {
        public CotizacionClienteConceptoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(CotizacionClienteConcepto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(CotizacionClienteConcepto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(CotizacionClienteConcepto entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<CotizacionClienteConcepto> ListarPor(CotizacionClienteConcepto entity)
        {
            List<CotizacionClienteConcepto> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cotizacion_Cliente_Concepto", cnn))
                {
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new CotizacionClienteConcepto
                            {
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Concepto = DataAccessHelper.ToInt32(odr["Cod_Concepto"]),
                                Cod_Tipo_Concepto = odr["Cod_Tipo_Concepto"].ToString(),
                                Cod_Tipo_Precio = DataAccessHelper.ToInt32Null(odr["Cod_Tipo_Precio"]),
                                Cantidad_Meses = DataAccessHelper.ToInt32Null(odr["Cantidad_Meses"]),
                                Precio = DataAccessHelper.ToDouble(odr["Precio"]),
                                Vigente = DataAccessHelper.ToBool(odr["Vigente"]),
                                Fecha_Fin_Vigencia = DataAccessHelper.ToDateTimeNull(odr["Fecha_Fin_Vigencia"]),
                                Concepto = new Concepto
                                {
                                    CONCEPTO = odr["Concepto"].ToString(),
                                    Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                },
                                TipoConcepto = new TipoConcepto
                                {
                                    Tipo_Concepto = odr["Tipo_Concepto"].ToString()
                                },
                                TipoPrecio = new TipoPrecio
                                {
                                    Tipo_Precio = odr["Tipo_Precio"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public IEnumerable<CotizacionClienteConcepto> ListarRecursosAsignados(CotizacionClienteConcepto entity)
        {
            List<CotizacionClienteConcepto> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cotizacion_Cliente_Concepto_Asignado", cnn))
                {
                    cmd.Parameters.Add("cod_concepto", SqlDbType.Int).Value = entity.Cod_Concepto;
                    cmd.Parameters.Add("vigente", SqlDbType.Bit).Value = entity.Vigente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new CotizacionClienteConcepto
                            {
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Concepto = DataAccessHelper.ToInt32(odr["Cod_Concepto"]),
                                Cod_Tipo_Concepto = odr["Cod_Tipo_Concepto"].ToString(),
                                Vigente = DataAccessHelper.ToBool(odr["Vigente"]),
                                Fecha_Fin_Vigencia = DataAccessHelper.ToDateTimeNull(odr["Fecha_Fin_Vigencia"]),
                                Concepto = new Concepto
                                {
                                    CONCEPTO = odr["Concepto"].ToString()
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public CotizacionClienteConcepto ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(CotizacionClienteConcepto entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Cotizacion_Cliente_Concepto", GetConnection()))
            {
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("cod_concepto", SqlDbType.Int).Value = entity.Cod_Concepto;
                cmd.Parameters.Add("cod_tipo_concepto", SqlDbType.VarChar).Value = entity.Cod_Tipo_Concepto;
                cmd.Parameters.Add("cod_tipo_precio", SqlDbType.Int).Value = entity.Cod_Tipo_Precio;
                cmd.Parameters.Add("precio", SqlDbType.Money).Value = entity.Precio;
                cmd.Parameters.Add("cantidad_meses", SqlDbType.Int).Value = entity.Cantidad_Meses;
                cmd.Parameters.Add("vigente", SqlDbType.Bit).Value = entity.Vigente;
                cmd.Parameters.Add("fecha_fin_vigencia", SqlDbType.Date).Value = entity.Fecha_Fin_Vigencia;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
