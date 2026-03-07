using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Enum;
using Tareo.Infrastructure.Interfaces.Service;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models;
using Tareo.Web.Models.CotizacionCliente;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class HomeController : BaseSesionController
    {
        private readonly ICipherService cipherService;

        public HomeController(ICipherService cipherService)
        {
            this.cipherService = cipherService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> IrATareo(string key)
        {
            try
            {
                var codCotizacion = cipherService.Decrypt(key);
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionCliente/{codCotizacion}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<CotizacionClienteViewModel>>(
                            await response.Content.ReadAsStringAsync(),
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (data != null && data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()) && data.Respuesta != null)
                        {
                            var cot = data.Respuesta;
                            SetSesion<dynamic>(Constantes.VariablesSesion.CLIENTE, new
                            {
                                codCliente = cot.CodCliente,
                                codUnidadCliente = cot.CodUnidadCliente,
                                codFrenteCliente = cot.CodFrenteCliente,
                                codCotizacionCliente = cot.CodCotizacionCliente
                            });
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Si falla, ir a Tareo/Index sin preseleccion
            }

            return Redirect("/Tareo/Index");
        }
    }
}
