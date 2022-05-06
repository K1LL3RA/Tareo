using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Models;

namespace Tareo.Web.Controllers.Base
{
    public class BaseSesionController : BaseController
    {
        protected T GetSesion<T>(string key)
        {
            var value = HttpContext.Session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

        protected string GetCurrentUserLogin()
        {
            return GetSesion<string>(Constantes.VariablesSesion.USUARIO_LOGIN);
        }
        //protected UsuarioModel GetCurrentUser()
        //{
        //    return GetSesion<UsuarioModel>(Constantes.VariablesSesion.USUARIO);
        //}

        //protected string GetCurrentUserFullName()
        //{
        //    var usuario = GetSesion<UsuarioModel>(Constantes.VariablesSesion.USUARIO);
        //    return usuario.Nombres.Split(' ')[0] + " " + usuario.ApellidoPaterno.Trim() + " " + usuario.ApellidoMaterno.Trim();
        //}
        protected void SetTempMessage(string message)
        {
            TempData[Constantes.VariablesTempData.MENSAJE] = message;
        }

        protected async Task<APIMessage<IEnumerable<ItemModel>>> ListarItemPor(string tipo, string filtro)
        {
            using (var httpClient = new System.Net.Http.HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Item?tipo={tipo}&filtro={filtro}"))
                {
                    return JsonSerializer.Deserialize<APIMessage<IEnumerable<ItemModel>>>(await response.Content.ReadAsStringAsync());
                }
            }
        }
    }
}
