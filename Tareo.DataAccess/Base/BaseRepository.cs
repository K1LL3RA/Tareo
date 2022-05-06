using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess.Base
{
    public class BaseRepository
    {
        private SqlConnection sqlConnection = null;
        private SqlTransaction sqlTransaction = null;
        private readonly IConnectionStringProvider connectionStringProvider;
        public BaseRepository(IConnectionStringProvider connectionStringProvider)
        {
            this.connectionStringProvider = connectionStringProvider;
        }
        protected SqlConnection GetConnection()
        {
            return sqlConnection ?? new SqlConnection(connectionStringProvider.GetConnectionString());
        }
        protected IDataReader ExecuteReader(SqlCommand cmd, CommandType type = CommandType.StoredProcedure)
        {
            cmd.CommandType = type;
            OpenConnection(sqlConnection ?? cmd.Connection);
            return cmd.ExecuteReader();
        }
        protected void ExecuteNonQuery(SqlCommand cmd, CommandType type = CommandType.StoredProcedure)
        {
            cmd.CommandType = type;
            cmd.Transaction = sqlTransaction;
            OpenConnection(sqlConnection ?? cmd.Connection);
            cmd.ExecuteNonQuery();
        }
        protected object ExecuteScalar(SqlCommand cmd, CommandType type = CommandType.StoredProcedure)
        {
            cmd.CommandType = type;
            cmd.Transaction = sqlTransaction;
            OpenConnection(sqlConnection ?? cmd.Connection);
            return cmd.ExecuteScalar();
        }
        public object BeginTransaction(object transaccion = null, bool serializable = false)
        {
            if (transaccion == null)
            {
                sqlConnection = GetConnection();
                OpenConnection(sqlConnection);
                sqlTransaction = sqlConnection.BeginTransaction(serializable ? IsolationLevel.Serializable : IsolationLevel.ReadCommitted);
            }
            else
            {
                sqlConnection = ((SqlTransaction)transaccion).Connection;
                OpenConnection(sqlConnection);
                sqlTransaction = (SqlTransaction)transaccion;
            }
            return sqlTransaction;
        }

        public void Commit()
        {
            sqlTransaction.Commit();
            sqlTransaction.Dispose();
            sqlConnection.Dispose();
        }

        public void Rollback()
        {
            if (sqlTransaction != null)
            {
                sqlTransaction.Rollback();
                sqlTransaction.Dispose();
            }
            if(sqlConnection != null)
                sqlConnection.Dispose();
        }
        #region "Metodos Privados"
        private void OpenConnection(SqlConnection currentConnection)
        {
            if (currentConnection != null && currentConnection.State != ConnectionState.Open)
                currentConnection.Open();
        }
        #endregion
    }
}
