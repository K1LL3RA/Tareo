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
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class UsuarioRepository : BaseRepository, IUsuarioRepository
    {
        public UsuarioRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public Usuario ObtenerUsuarioLogin(string usuario)
        {
            Usuario retval = null;
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Usuario_Login", cnn))
                {
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = usuario;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        if (odr.Read())
                        {
                            retval = new Usuario
                            {
                                USUARIO = odr["usuario"].ToString(),
                                Contrasena = odr["contrasena"].ToString(),
                                Nombres = odr["Nombres"].ToString()
                            };
                        }
                    }
                }
            }
            return retval;
        }
    }
}
