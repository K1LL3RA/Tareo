using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Enum;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.Reporte;

namespace Tareo.Web.Controllers.ApiClient
{
    [SessionCheck]
    public class APIUtilExcelController : BaseSesionController
    {
        [HttpGet]
        public async Task<IActionResult> File(string id)
        {
            try
            {
                var archivo = Path.Combine(Constantes.RutaArchivos.TEMPORAL, id);
                var byteExcel = await System.IO.File.ReadAllBytesAsync(archivo);
                System.IO.File.Delete(archivo);
                return File(byteExcel, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", Path.GetFileName(archivo));
            }
            catch (Exception ex)
            {
                return JsonError(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ReporteValorizacion(FiltroReporteValorizacionModel model)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/UtilExcel/ReporteValorizacion", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<string>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {

                            return JsonOk(Path.GetFileName(data.Respuesta));
                        }
                        else
                            return JsonError(data.Header.Descripcion);
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonError(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ReporteTareo(FiltroReporteTareoModel model)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/UtilExcel/ReporteTareo", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<string>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {

                            return JsonOk(Path.GetFileName(data.Respuesta));
                        }
                        else
                            return JsonError(data.Header.Descripcion);
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonError(ex.Message);
            }
        }
    }
}
