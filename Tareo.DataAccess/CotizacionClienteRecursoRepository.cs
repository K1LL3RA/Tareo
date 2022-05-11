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
    public class CotizacionClienteRecursoRepository : BaseRepository, ICotizacionClienteRecursoRepository
    {
        public CotizacionClienteRecursoRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(CotizacionClienteRecurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(CotizacionClienteRecurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(CotizacionClienteRecurso entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<CotizacionClienteRecurso> ListarPor(CotizacionClienteRecurso entity)
        {
            List<CotizacionClienteRecurso> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cotizacion_Cliente_Recurso", cnn))
                {
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new CotizacionClienteRecurso
                            {
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Cargo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Cargo_Recurso"]),
                                Cod_Tipo_Precio = DataAccessHelper.ToInt32(odr["Cod_Tipo_Precio"]),
                                Cantidad_Meses = DataAccessHelper.ToInt32Null(odr["Cantidad_Meses"]),
                                Observacion = odr["Observacion"].ToString(),
                                Precio = DataAccessHelper.ToDouble(odr["Precio"]),
                                Vigente = DataAccessHelper.ToBool(odr["Vigente"]),
                                Fecha_Fin_Vigencia = DataAccessHelper.ToDateTimeNull(odr["Fecha_Fin_Vigencia"]),
                                Recurso = new Recurso
                                {
                                    Cod_Tipo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Tipo_Recurso"]),
                                    Nombres = odr["Nombres"].ToString(),
                                    TipoRecurso = new TipoRecurso
                                    {
                                        Tipo_Recurso = odr["Tipo_Recurso"].ToString()
                                    }
                                },
                                CargoRecurso = new CargoRecurso
                                {
                                    Cargo_Recurso = odr["Cargo_Recurso"].ToString()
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

        public IEnumerable<CotizacionClienteRecurso> ListarRecursosAsignados(CotizacionClienteRecurso entity)
        {
            List<CotizacionClienteRecurso> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Cotizacion_Cliente_Recurso_Asignado", cnn))
                {
                    cmd.Parameters.Add("cod_recurso", SqlDbType.Int).Value = entity.Cod_Recurso;
                    cmd.Parameters.Add("vigente", SqlDbType.Bit).Value = entity.Vigente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new CotizacionClienteRecurso
                            {
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Recurso = DataAccessHelper.ToInt32(odr["Cod_Recurso"]),
                                Cod_Cargo_Recurso = DataAccessHelper.ToInt32(odr["Cod_Cargo_Recurso"]),
                                Vigente = DataAccessHelper.ToBool(odr["Vigente"]),
                                Fecha_Fin_Vigencia = DataAccessHelper.ToDateTimeNull(odr["Fecha_Fin_Vigencia"]),
                                CargoRecurso = new CargoRecurso
                                {
                                    Cargo_Recurso = odr["Cargo_Recurso"].ToString()
                                },
                                CotizacionCliente = new CotizacionCliente
                                {
                                    Numero = odr["Numero"].ToString(),
                                    Descripcion = odr["Descripcion"].ToString(),
                                    FrenteCliente = new FrenteCliente
                                    {
                                        ContratoCliente = new ContratoCliente
                                        {
                                            Cliente = new Cliente
                                            {
                                                Razon_Social = odr["Razon_Social"].ToString()
                                            }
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

        public CotizacionClienteRecurso ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(CotizacionClienteRecurso entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Cotizacion_Cliente_Recurso", GetConnection()))
            {
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("cod_recurso", SqlDbType.Int).Value = entity.Cod_Recurso;
                cmd.Parameters.Add("cod_cargo_recurso", SqlDbType.Int).Value = entity.Cod_Cargo_Recurso;
                cmd.Parameters.Add("cod_tipo_precio", SqlDbType.Int).Value = entity.Cod_Tipo_Precio;
                cmd.Parameters.Add("precio", SqlDbType.Money).Value = entity.Precio;
                cmd.Parameters.Add("cantidad_meses", SqlDbType.Int).Value = entity.Cantidad_Meses;
                cmd.Parameters.Add("observacion", SqlDbType.VarChar).Value = entity.Observacion;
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
