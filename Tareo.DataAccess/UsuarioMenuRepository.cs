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
using Tareo.Infrastructure.Helper;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class UsuarioMenuRepository : BaseRepository, IUsuarioMenuRepository
    {
        public UsuarioMenuRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public IEnumerable<UsuarioMenu> ListarPor(UsuarioMenu entity)
        {
            List<UsuarioMenu> retval = new List<UsuarioMenu>();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand("Sp_Sel_Usuario_Menu", cnn))
                {
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = entity.Usuario;
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new UsuarioMenu
                            {
                                Cod_Menu = DataAccessHelper.ToInt32(odr["Cod_Menu"]),
                                Menu = new Menu
                                {
                                    Titulo = odr["Titulo"].ToString(),
                                    Icono = odr["Icono"].ToString(),
                                    Contralador = odr["Contralador"].ToString(),
                                    Accion = odr["Accion"].ToString(),
                                    Cod_Menu_Padre = DataAccessHelper.ToInt32Null(odr["Cod_Menu_Padre"])
                                }
                            });
                        }
                    }
                }
            }
            return retval;
        }

        public UsuarioMenu ObtenerPorId(string id)
        {
            throw new NotImplementedException();
        }
    }
}
