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
    public class ValorizacionConceptoCotizacionRepository : BaseRepository, IValorizacionConceptoCotizacionRepository
    {
        public ValorizacionConceptoCotizacionRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public int Actualizar(ValorizacionConceptoCotizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.UPDATE);
        }

        public int Agregar(ValorizacionConceptoCotizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.INSERT);
        }

        public int Eliminar(ValorizacionConceptoCotizacion entity)
        {
            return EjecutarMantenimiento(entity, Constantes.AccionDB.DELETE);
        }

        public IEnumerable<ValorizacionConceptoCotizacion> ListarPor(ValorizacionConceptoCotizacion entity)
        {
            throw new NotImplementedException();
        }

        public ValorizacionConceptoCotizacion ObtenerPorId(int id)
        {
            throw new NotImplementedException();
        }
        #region "Metodos Privados"
        private int EjecutarMantenimiento(ValorizacionConceptoCotizacion entity, string operacion)
        {
            using (var cmd = new SqlCommand("Sp_Valorizacion_Concepto_Cotizacion", GetConnection()))
            {
                cmd.Parameters.Add("cod_valorizacion", SqlDbType.Int).Value = entity.Cod_Valorizacion;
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
