using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Enum;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models;

namespace Tareo.Web.Controllers
{
    public class LoginController : BaseController
    {
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString(Constantes.VariablesSesion.USUARIO_LOGIN) == null)
                return View();
            else
                return RedirectToAction("index", "home");
        }
        [HttpPost]
        public async Task<IActionResult> Login(UsuarioModel model)
        {
            try
            {
                model.Usuario = model.Usuario.ToLower();
                var data = await IniciarSesion(model);
                if (data.Header.Codigo == HeaderEnum.Correcto.ToString())
                {
                    data.Respuesta.Usuario = model.Usuario;
                    SetSesion(Constantes.VariablesSesion.USUARIO, data.Respuesta);
                    SetSesion(Constantes.VariablesSesion.USUARIO_LOGIN, model.Usuario);
                    var dataMenu = await ListarMenu(model.Usuario);
                    if (dataMenu.Header.Codigo == HeaderEnum.Correcto.ToString())
                        SetSesion(Constantes.VariablesSesion.MENU, dataMenu.Respuesta);
                    if (!string.IsNullOrEmpty(model.UrlDestino))
                        return Redirect(Url.Content("~") + model.UrlDestino);
                    return RedirectToAction("index", "home");
                }
                else
                {
                    ModelState.AddModelError("", data.Header.Descripcion);
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }
        [HttpGet]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("login");
        }
        #region "Metodos Privados"
        private async Task<APIMessage<UsuarioModel>> IniciarSesion(UsuarioModel usuario)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Usuario/Login", new StringContent(JsonSerializer.Serialize(usuario), Encoding.UTF8, "application/json")))
                {
                    return JsonSerializer.Deserialize<APIMessage<UsuarioModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
        }
        private async Task<APIMessage<IEnumerable<MenuModel>>> ListarMenu(string usuario)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/UsuarioMenu?usuario={usuario}"))
                {
                    return JsonSerializer.Deserialize<APIMessage<IEnumerable<MenuModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
        }
        #endregion
    }
}
