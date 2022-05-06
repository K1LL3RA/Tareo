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
    public class TareoConceptoCotizacionRepository : BaseRepository, ITareoConceptoCotizacionRepository
    {
        public TareoConceptoCotizacionRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(TareoConceptoCotizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(TareoConceptoCotizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(TareoConceptoCotizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<TareoConceptoCotizacion> ListarPor(TareoConceptoCotizacion entity)
        {
            List<TareoConceptoCotizacion> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Tareo_Concepto_Cotizacion", cnn))
                {
                    cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.VarChar).Value = entity.Cod_Cotizacion_Cliente;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new TareoConceptoCotizacion
                            {
                                Cod_Tareo = DataAccessHelper.ToInt32(odr["Cod_Tareo"]),
                                Cod_Cotizacion_Cliente = DataAccessHelper.ToInt32(odr["Cod_Cotizacion_Cliente"]),
                                Cod_Concepto = DataAccessHelper.ToInt32(odr["Cod_Concepto"]),
                                Cantidad = DataAccessHelper.ToInt32(odr["Cantidad"])
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public TareoConceptoCotizacion ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(TareoConceptoCotizacion entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Tareo_Concepto_Cotizacion", GetConnection()))
            {
                cmd.Parameters.Add("cod_tareo", SqlDbType.Int).Value = entity.Cod_Tareo;
                cmd.Parameters.Add("cod_cotizacion_cliente", SqlDbType.Int).Value = entity.Cod_Cotizacion_Cliente;
                cmd.Parameters.Add("cod_concepto", SqlDbType.Int).Value = entity.Cod_Concepto;
                cmd.Parameters.Add("cantidad", SqlDbType.Int).Value = entity.Cantidad;
                cmd.Parameters.Add("monto_total", SqlDbType.Money).Value = entity.Monto_Total;
                cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario_Creacion ?? entity.Usuario_Modificacion;
                cmd.Parameters.Add("accion", SqlDbType.Char).Value = operacion;
                return DataAccessHelper.ToInt32(ExecuteScalar(cmd));
            }
        }
        #endregion
    }
}
