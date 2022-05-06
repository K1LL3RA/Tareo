using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using Tareo.DataAccess.Base;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Enum;
using Tareo.Infrastructure.Interfaces.Provider;

namespace Tareo.DataAccess
{
    public class ItemRepository : BaseRepository, IItemRepository
    {
        public ItemRepository(IConnectionStringProvider connectionStringProvider) : base(connectionStringProvider)
        {
        }

        public IEnumerable<Item> ListarPorTipo(string tipo, object filtro)
        {
            List<Item> retval = new();
            using (var cnn = GetConnection())
            {
                using (var cmd = new SqlCommand(GetSqlCommand(tipo), cnn))
                {
                    SetParameters(tipo, cmd, filtro);
                    using (IDataReader odr = ExecuteReader(cmd))
                    {
                        while (odr.Read())
                        {
                            retval.Add(new Item
                            {
                                Codigo = odr[0].ToString(),
                                Valor = odr[1].ToString()
                            });
                        }
                    }
                }
            }
            return retval;
        }
        #region "Metodos Privados"
        private void SetParameters(string tipo, SqlCommand cmd, object parametro)
        {
            switch (Enum.Parse<TipoItemEnum>(tipo))
            {
                case TipoItemEnum.CentroCosto:
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = parametro;
                    break;
                case TipoItemEnum.UnidadCliente:
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = parametro;
                    break;
                case TipoItemEnum.CotizacionCliente:
                    cmd.Parameters.Add("cod_frente_cliente", SqlDbType.Int).Value = parametro;
                    break;
                case TipoItemEnum.CargoRecurso:
                    cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = parametro.ToString().Split("|")[0]; 
                    cmd.Parameters.Add("cod_tipo_recurso", SqlDbType.Int).Value = parametro.ToString().Split("|")[1];
                    break;
                case TipoItemEnum.ContratoCliente:
                    cmd.Parameters.Add("cod_cliente", SqlDbType.Int).Value = parametro.ToString().Split("|")[0];
                    cmd.Parameters.Add("usuario", SqlDbType.VarChar).Value = parametro.ToString().Split("|")[1];
                    break;
                case TipoItemEnum.FrenteCliente:
                    if(parametro.ToString().Contains("|"))
                        cmd.Parameters.Add("cod_unidad_cliente", SqlDbType.Int).Value = parametro.ToString().Split("|")[1];
                    else
                        cmd.Parameters.Add("cod_contrato_cliente", SqlDbType.Int).Value = parametro;
                    break;
                default:
                    break;
            }
        }
        private string GetSqlCommand(string tipo)
        {
            return Enum.Parse<TipoItemEnum>(tipo) switch
            {
                TipoItemEnum.Cliente => "Sp_Sel_Cbo_Cliente",
                TipoItemEnum.CentroCosto => "Sp_Sel_Cbo_Centro_Costo",
                TipoItemEnum.Moneda => "Sp_Sel_Cbo_Moneda",
                TipoItemEnum.TipoRecurso => "Sp_Sel_Cbo_Tipo_Recurso",
                TipoItemEnum.TipoPrecio => "Sp_Sel_Cbo_Tipo_Precio",
                TipoItemEnum.UnidadCliente => "Sp_Sel_Cbo_Unidad_Cliente",
                TipoItemEnum.ContratoCliente => "Sp_Sel_Cbo_Contrato_Cliente",
                TipoItemEnum.CargoRecurso => "Sp_Sel_Cbo_Cargo_Recurso",
                TipoItemEnum.FrenteCliente => "Sp_Sel_Cbo_Frente_Cliente",
                TipoItemEnum.TipoConcepto => "Sp_Sel_Cbo_Tipo_Concepto",
                TipoItemEnum.Concepto => "Sp_Sel_Cbo_Concepto",
                TipoItemEnum.CotizacionCliente => "Sp_Sel_Cbo_Cotizacion_Cliente",
                _ => throw new Exception($"Tipo de Item [{tipo}] inválido"),
            };
        }
        #endregion
    }
}
