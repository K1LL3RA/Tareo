using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Enum;
using Tareo.Infrastructure.Interfaces.Service;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models;
using Tareo.Web.Models.CargoRecurso;
using Tareo.Web.Models.Cliente;
using Tareo.Web.Models.Concepto;
using Tareo.Web.Models.ContratoCliente;
using Tareo.Web.Models.CotizacionCliente;
using Tareo.Web.Models.CotizacionClienteConcepto;
using Tareo.Web.Models.FrenteCliente;
using Tareo.Web.Models.FrenteClienteRecurso;
using Tareo.Web.Models.Recurso;
using Tareo.Web.Models.Tareo;
using Tareo.Web.Models.TareoConceptoCotizacion;
using Tareo.Web.Models.TipoTareo;
using Tareo.Web.Models.UnidadCliente;
using Tareo.Web.Models.Valorizacion;
using Tareo.Web.Models.ValorizacionAdjunto;
using Tareo.Web.Models.Vistas;

namespace Tareo.Web.Controllers.ApiClient
{
    [SessionCheck]
    public class APIClientController : BaseSesionController
    {
        private readonly ICipherService cipherService;
        public APIClientController(ICipherService cipherService)
        {
            this.cipherService = cipherService;
        }
        #region "Tareo"
        [HttpGet]
        public async Task<IActionResult> ListarTareo(int codFrenteCliente, int codCliente, int codUnidadCliente, int codCotizacionCliente, string fechaDesde, string fechaHasta)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Tareo?CodFrenteCliente={codFrenteCliente}&CodCliente={codCliente}&CodUnidadCliente={codUnidadCliente}&CodCotizacionCliente={codCotizacionCliente}&FechaDesde={fechaDesde}&FechaHasta={fechaHasta}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<TareoRecursoModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            //mantener ultimo filtro
                            //SetSesion<dynamic>(Constantes.VariablesSesion.TAREO, new { codCargo = car });
                            data.Respuesta.ToList().ForEach(x =>
                            {
                                x.Key = cipherService.Encrypt(x.CodRecurso.ToString());
                                x.Tareos.ToList().ForEach(t =>
                                {
                                    if (t.CodTareo > 0)
                                    {
                                        t.Key = cipherService.Encrypt(t.CodTareo.ToString());
                                        t.KeyCotizacionCliente = cipherService.Encrypt(t.CodCotizacionCliente.ToString());
                                    }
                                    else
                                    {
                                        t.Key = "";
                                        t.KeyCotizacionCliente = "";
                                    }
                                });
                            });
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarTareo(IEnumerable<TareoViewModel> model)
        {
            try
            {
                var tareoBase = model.FirstOrDefault(x => !string.IsNullOrEmpty(x.KeyCotizacionCliente));
                if (tareoBase != null)
                    tareoBase.CodCotizacionCliente = int.Parse(cipherService.Decrypt(tareoBase.KeyCotizacionCliente));
                model.ToList().ForEach(x =>
                {
                    x.CodCotizacionCliente = tareoBase != null ? tareoBase.CodCotizacionCliente : x.CodCotizacionCliente;//prev. modo dev navegador
                    x.CodRecurso = int.Parse(cipherService.Decrypt(x.KeyRecurso));
                    x.UsuarioCreacion = GetCurrentUserLogin();
                    if (!string.IsNullOrEmpty(x.Key))
                        x.CodTareo = int.Parse(cipherService.Decrypt(x.Key));
                });
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Tareo", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (!data.Header.Codigo.Equals(HeaderEnum.Incorrecto.ToString()))
                        {
                            //var msg = "Registro creado correctamente.";
                            //SetTempMessage(msg);
                            return JsonOk(data);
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
        #endregion
        #region "Tareo Concepto"
        [HttpPost]
        public async Task<IActionResult> AgregarTareoConceptoCotizacion(IEnumerable<TareoConceptoCotizacionViewModel> model)
        {
            try
            {
                var tareoBase = model.First();
                tareoBase.CodCotizacionCliente = int.Parse(cipherService.Decrypt(tareoBase.KeyCotizacionCliente));
                model.ToList().ForEach(x =>
                {
                    x.CodCotizacionCliente =  tareoBase.CodCotizacionCliente;
                    x.CodTareo = int.Parse(cipherService.Decrypt(x.KeyTareo));
                    x.UsuarioCreacion = GetCurrentUserLogin();
                });
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/TareoConceptoCotizacion", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (!data.Header.Codigo.Equals(HeaderEnum.Incorrecto.ToString()))
                        {
                            //var msg = "Registro creado correctamente.";
                            //SetTempMessage(msg);
                            return JsonOk(data);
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
        #endregion
        #region "Valorizacion"
        [HttpGet]
        public async Task<IActionResult> ListarValorizacion(int? codCliente, int? codUnidadCliente, int? codFrenteCliente, int? codCotizacionCliente, string fechaDesde, string fechaHasta)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Valorizacion?CodCliente={codCliente ?? 0}&CodUnidadCliente={codUnidadCliente ?? 0}&CodFrenteCliente={codFrenteCliente ?? 0}&CodCotizacionCliente={codCotizacionCliente ?? 0}&FechaInicio={fechaDesde}&FechaTermino={fechaHasta}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<ValorizacionIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodValorizacion.ToString()));
                            //mantener ultimo filtro
                            SetSesion<dynamic>(Constantes.VariablesSesion.VALORIZACION, new { codCliente, codUnidadCliente, codCotizacionCliente, codFrenteCliente, fechaDesde, fechaHasta });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerValorizacionPorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Valorizacion/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<ValorizacionViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = cipherService.Encrypt(data.Respuesta.CodValorizacion.ToString());
                            data.Respuesta.KeyCotizacionCliente = cipherService.Encrypt(data.Respuesta.CodCotizacionCliente.ToString());
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarValorizacion(ValorizacionViewModel model)
        {
            try
            {
                var tareoBase = model.Tareos.First(x => !string.IsNullOrEmpty(x.KeyCotizacionCliente));
                model.CodCotizacionCliente = int.Parse(cipherService.Decrypt(tareoBase.KeyCotizacionCliente));
                model.UsuarioCreacion = GetCurrentUserLogin();
                model.Tareos.ToList().ForEach(x =>
                {
                    if (!string.IsNullOrEmpty(x.KeyRecurso))
                        x.CodRecurso = int.Parse(cipherService.Decrypt(x.KeyRecurso));
                    if (!string.IsNullOrEmpty(x.Key))
                        x.CodTareo = int.Parse(cipherService.Decrypt(x.Key));
                });
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Valorizacion", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (!data.Header.Codigo.Equals(HeaderEnum.Incorrecto.ToString()))
                        {
                            //var msg = "Registro creado correctamente.";
                            //SetTempMessage(msg);
                            return JsonOk(data);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarValorizacion(ValorizacionViewModel model)
        {
            try
            {
                model.CodValorizacion = int.Parse(cipherService.Decrypt(model.Key));
                model.UsuarioModificacion = GetCurrentUserLogin();
                if (model.Adjuntos != null)
                {
                    int idxAdjunto = 0;
                    foreach (var x in model.Adjuntos)
                    {
                        if (!x.Key.StartsWith("NW-"))
                            x.CodValorizacionAdjunto = int.Parse(cipherService.Decrypt(x.Key));
                        x.FileAdjunto = Request.Form.Files.SingleOrDefault(file => file.Name == $"adjuntos[{idxAdjunto}][fileAdjunto]");
                        if (x.FileAdjunto != null && x.FileAdjunto.Length > 0)
                        {
                            x.Ruta = Path.Combine(Constantes.RutaArchivos.VALORIZACION, model.CodValorizacion.ToString());
                            if (!Directory.Exists(x.Ruta))
                                Directory.CreateDirectory(x.Ruta);
                            x.Ruta = Path.Combine(x.Ruta, $"{x.TipoAdjunto}_{(x.CodValorizacion == 0 ? x.Key : x.CodValorizacion)}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(x.FileAdjunto.FileName)}");
                            using (var stream = new FileStream(x.Ruta, FileMode.Create))
                                await x.FileAdjunto.CopyToAsync(stream);
                        }
                        else
                            x.Ruta = null;
                        idxAdjunto++;
                    }
                }
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Valorizacion", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (!data.Header.Codigo.Equals(HeaderEnum.Incorrecto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(data);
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
        public async Task<IActionResult> PreAgregarValorizacion(ValorizacionViewModel model)
        {
            try
            {
                var tareoBase = model.Tareos.First(x => !string.IsNullOrEmpty(x.KeyCotizacionCliente));
                model.CodCotizacionCliente = int.Parse(cipherService.Decrypt(tareoBase.KeyCotizacionCliente));
                model.UsuarioCreacion = GetCurrentUserLogin();
                model.Tareos.ToList().ForEach(x =>
                {
                    if (!string.IsNullOrEmpty(x.KeyRecurso))
                        x.CodRecurso = int.Parse(cipherService.Decrypt(x.KeyRecurso));
                    if (!string.IsNullOrEmpty(x.Key))
                        x.CodTareo = int.Parse(cipherService.Decrypt(x.Key));
                });
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Valorizacion/PreRegistro", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<PreValorizacionModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (!data.Header.Codigo.Equals(HeaderEnum.Incorrecto.ToString()))
                        {
                            //var msg = "Registro creado correctamente.";
                            //SetTempMessage(msg);
                            return JsonOk(data);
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
        [HttpGet]
        public async Task<IActionResult> ListarValorizacionConceptosFacturados(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Valorizacion/ConceptosFacturados/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<VConceptoValorizacionModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            return JsonOk(data.Respuesta);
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
        #endregion
        #region "Cliente"
        [HttpGet]
        public async Task<IActionResult> ListarCliente(string ruc, string razonSocial)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Cliente?Ruc={HttpUtility.UrlEncode(ruc)}&RazonSocial={HttpUtility.UrlEncode(razonSocial)}&Usuario={GetCurrentUserLogin()}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<ClienteModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodCliente.ToString()));
                            //mantener ultimo filtro
                            SetSesion<dynamic>(Constantes.VariablesSesion.CLIENTE, new { ruc, razonSocial });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerClientePorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Cliente/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<ClienteViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = cipherService.Encrypt(data.Respuesta.CodCliente.ToString());
                            return JsonOk(data.Respuesta);
                        }
                        else
                            return JsonError(data.Header.Descripcion);
                    }
                }
            }
            catch(Exception ex)
            {
                return JsonError(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> AgregarCliente(ClienteViewModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Cliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
                        }
                        else
                            return JsonError(data.Header.Descripcion);
                    }
                }
            }catch(Exception ex)
            {
                return JsonError(ex.Message);
            }
        }
        [HttpPut]
        public async Task<IActionResult> ActualizarCliente(ClienteViewModel model)
        {
            model.UsuarioModificacion = GetCurrentUserLogin();
            model.CodCliente = int.Parse(cipherService.Decrypt(model.Key));
            if (model.Unidades != null)
            {
                model.Unidades.ToList().ForEach(x =>
                {
                    if (!x.Key.StartsWith("NW-"))
                        x.CodUnidadCliente = int.Parse(cipherService.Decrypt(x.Key));
                });
            }
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Cliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        var msg = "Registro actualizado correctamente.";
                        SetTempMessage(msg);
                        return JsonOk(msg);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #region "Metodos Privados"
        private async Task<APIMessage<IEnumerable<ClienteModel>>> ListarClientePor(string ruc, string razonSocial)
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Cliente?Ruc={HttpUtility.UrlEncode(ruc)}&RazonSocial={HttpUtility.UrlEncode(razonSocial)}"))
                {
                    return JsonSerializer.Deserialize<APIMessage<IEnumerable<ClienteModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
            }
        }
        #endregion
        #endregion
        #region "Unidad Cliente"
        [HttpGet]
        public async Task<IActionResult> ListarUnidadCliente(string keyCliente)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/UnidadCliente?CodCliente={cipherService.Decrypt(keyCliente)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<UnidadClienteModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodUnidadCliente.ToString()));
                            return JsonOk(data.Respuesta);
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
        #endregion
        #region "Contrato Cliente"
        [HttpGet]
        public async Task<IActionResult> ListarContratoCliente(int? codCliente, string numeroContrato)
        {
            try
            {
                var clientes = await ListarClientePor(null, null);
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/ContratoCliente?CodCliente={codCliente ?? 0}&NumeroContrato={HttpUtility.UrlEncode(numeroContrato)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<ContratoClienteIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var contratos = from co in data.Respuesta
                                            join cli in clientes.Respuesta on co.CodCliente equals cli.CodCliente
                                            select co;
                            contratos.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodContratoCliente.ToString()));
                            //mantener ultimo filtro
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodContratoCliente.ToString()));
                            SetSesion<dynamic>(Constantes.VariablesSesion.CONTRATO_CLIENTE, new { codCliente, numeroContrato });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerContratoClientePorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/ContratoCliente/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<ContratoClienteViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = id;
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarContratoCliente(ContratoClienteViewModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/ContratoCliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarContratoCliente(ContratoClienteViewModel model)
        {
            model.UsuarioModificacion = GetCurrentUserLogin();
            model.CodContratoCliente = int.Parse(cipherService.Decrypt(model.Key));
            if (model.CargoRecursos != null)
            {
                model.CargoRecursos.ToList().ForEach(x =>
                {
                    if (!x.Key.StartsWith("NW-"))
                        x.CodContratoCliente = int.Parse(cipherService.Decrypt(x.Key));
                });
            }
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/ContratoCliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        var msg = "Registro actualizado correctamente.";
                        SetTempMessage(msg);
                        return JsonOk(msg);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
        #region "Items"
        [HttpGet]
        public async Task<IActionResult> ListarItemPorTipo(string tipo, string filtro)
        {
            if (tipo == ((int)TipoItemEnum.CentroCosto).ToString() || tipo == ((int)TipoItemEnum.ContratoCliente).ToString())
            {
                if (filtro == null)
                    filtro = GetCurrentUserLogin();
                else
                    filtro += "|" + GetCurrentUserLogin();
            }
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Item?tipo={tipo}&filtro={filtro}"))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<ItemModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        return JsonOk(data.Respuesta.Select(x => new
                        {
                            x.Codigo,
                            x.Valor,
                            Key = cipherService.Encrypt(x.Codigo)
                        }));
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
        #region "Recurso"
        [HttpGet]
        public async Task<IActionResult> ListarRecurso(int? codTipoRecurso, string nombres)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Recurso?CodTipoRecurso={codTipoRecurso ?? 0}&Nombres={HttpUtility.UrlEncode(nombres)}&Usuario={GetCurrentUserLogin()}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<RecursoIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodRecurso.ToString()));
                            //mantener ultimo filtro
                            SetSesion<dynamic>(Constantes.VariablesSesion.RECURSO, new { codTipoRecurso, nombres });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerRecursoPorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Recurso/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<RecursoViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = id;
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarRecurso(RecursoViewModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Recurso", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarRecurso(RecursoViewModel model)
        {
            model.UsuarioModificacion = GetCurrentUserLogin();
            model.CodRecurso = int.Parse(cipherService.Decrypt(model.Key));
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Recurso", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        var msg = "Registro actualizado correctamente.";
                        SetTempMessage(msg);
                        return JsonOk(msg);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
        #region "Cargo Recurso"
        [HttpGet]
        public async Task<IActionResult> ListarCargoRecurso(string keyContratoCliente)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CargoRecurso?CodContratoCliente={cipherService.Decrypt(keyContratoCliente)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<CargoRecursoIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodCargoRecurso.ToString()));
                            //mantener ultimo filtro
                            //SetSesion<dynamic>(Constantes.VariablesSesion.CARGO_RECURSO, new { cargoRecurso });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerCargoRecursoPorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CargoRecurso/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<CargoRecursoViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = id;
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarCargoRecurso(CargoRecursoViewModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CargoRecurso", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarCargoRecurso(CargoRecursoViewModel model)
        {
            model.UsuarioModificacion = GetCurrentUserLogin();
            model.CodCargoRecurso = int.Parse(cipherService.Decrypt(model.Key));
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CargoRecurso", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        var msg = "Registro actualizado correctamente.";
                        SetTempMessage(msg);
                        return JsonOk(msg);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
        #region "Frente Cliente"
        [HttpGet]
        public async Task<IActionResult> ListarFrenteCliente(int? codCliente, int? codUnidadCliente, string numeroContrato, string frenteCliente)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/FrenteCliente?CodCliente={codCliente ?? 0}&CodUnidadCliente={codUnidadCliente??0}&NumeroContrato={HttpUtility.UrlEncode(numeroContrato)}&FrenteCliente={HttpUtility.UrlEncode(frenteCliente)}&Usuario={GetCurrentUserLogin()}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<FrenteClienteIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodFrenteCliente.ToString()));
                            //mantener ultimo filtro
                            SetSesion<dynamic>(Constantes.VariablesSesion.FRENTE_CLIENTE, new { codCliente, codUnidadCliente, numeroContrato, frenteCliente });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerFrenteClientePorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/FrenteCliente/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<FrenteClienteViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = id;
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarFrenteCliente(FrenteClienteViewModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/FrenteCliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarFrenteCliente(FrenteClienteViewModel model)
        {
            model.UsuarioModificacion = GetCurrentUserLogin();
            model.CodFrenteCliente = int.Parse(cipherService.Decrypt(model.Key));
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/FrenteCliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        var msg = "Registro actualizado correctamente.";
                        SetTempMessage(msg);
                        return JsonOk(msg);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
        #region "Cotizacion Cliente"
        [HttpGet]
        public async Task<IActionResult> ListarCotizacionCliente(int? codCliente, int? codUnidadCliente, int? codContratoCliente, int? codFrenteCliente, string descripcion)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionCliente?CodCliente={codCliente ?? 0}&CodUnidadCliente={codUnidadCliente ?? 0}&CodContratoCliente={codContratoCliente??0}&CodFrenteCliente={codFrenteCliente??0}&Descripcion={HttpUtility.UrlEncode(descripcion)}&Usuario={GetCurrentUserLogin()}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<CotizacionClienteIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodCotizacionCliente.ToString()));
                            //mantener ultimo filtro
                            SetSesion<dynamic>(Constantes.VariablesSesion.COTIZACION_CLIENTE, new { codCliente, codUnidadCliente, codContratoCliente, codFrenteCliente, descripcion });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ListarCotizacionDashboard()
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionCliente?CodCliente=0&CodUnidadCliente=0&CodContratoCliente=0&CodFrenteCliente=0&Descripcion=&Usuario={GetCurrentUserLogin()}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<CotizacionClienteIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodCotizacionCliente.ToString()));
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerCotizacionClientePorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionCliente/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<CotizacionClienteViewModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = id;
                            data.Respuesta.KeyFrenteCliente = cipherService.Encrypt(data.Respuesta.CodFrenteCliente.ToString());
                            if (!string.IsNullOrEmpty(data.Respuesta.Adjunto))
                                data.Respuesta.Adjunto = $"{Constantes.TipoRutaArchivo.COTIZACION}/{Path.GetFileName(data.Respuesta.Adjunto)}";
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarCotizacionCliente(CotizacionClienteViewModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                if (model.FileAdjunto != null && model.FileAdjunto.Length > 0)
                {
                    model.Adjunto = Path.Combine(Constantes.RutaArchivos.COTIZACION, $"{model.CodCliente}_{model.CodUnidadCliente}_{model.CodFrenteCliente}_{model.Numero}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(model.FileAdjunto.FileName)}");
                    using (var stream = new FileStream(model.Adjunto, FileMode.Create))
                        await model.FileAdjunto.CopyToAsync(stream);
                }
                if (model.Recursos != null)
                {
                    model.Recursos.ToList().ForEach(x =>
                    {
                        x.CodRecurso = int.Parse(cipherService.Decrypt(x.KeyRecurso));
                    });
                }
                //if (model.Conceptos != null)
                //{
                //    model.Conceptos.ToList().ForEach(x =>
                //    {
                //        x.CodConcepto = int.Parse(cipherService.Decrypt(x.KeyConcepto));
                //    });
                //}
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionCliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarCotizacionCliente(CotizacionClienteViewModel model)
        {
            try
            {
                model.UsuarioModificacion = GetCurrentUserLogin();
                model.CodCotizacionCliente = int.Parse(cipherService.Decrypt(model.Key));
                if (model.FileAdjunto != null && model.FileAdjunto.Length > 0)
                {
                    model.Adjunto = Path.Combine(Constantes.RutaArchivos.COTIZACION, $"{model.CodCliente}_{model.CodUnidadCliente}_{model.CodFrenteCliente}_{model.Numero}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(model.FileAdjunto.FileName)}");
                    using (var stream = new FileStream(model.Adjunto, FileMode.Create))
                        await model.FileAdjunto.CopyToAsync(stream);
                }
                if (model.Recursos != null)
                {
                    model.Recursos.ToList().ForEach(x =>
                    {
                        x.CodRecurso = int.Parse(cipherService.Decrypt(x.KeyRecurso));
                        if (!x.KeyCotizacionCliente.StartsWith("NW-"))
                            x.CodCotizacionCliente = int.Parse(cipherService.Decrypt(x.KeyCotizacionCliente));
                    });
                }
                if (model.Conceptos != null)
                {
                    model.Conceptos.ToList().ForEach(x =>
                    {
                        //x.CodConcepto = int.Parse(cipherService.Decrypt(x.KeyConcepto));
                        if (!x.KeyCotizacionCliente.StartsWith("NW-"))
                            x.CodCotizacionCliente = int.Parse(cipherService.Decrypt(x.KeyCotizacionCliente));
                    });
                }
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionCliente", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro actualizado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
                        }
                        else
                            return JsonError(data.Header.Descripcion);
                    }
                }
            }catch(Exception ex)
            {
                return JsonError(ex.Message);
            }
        }
        #endregion
        #region "Cotizacion Cliente Recurso"
        [HttpGet]
        public async Task<IActionResult> ListarCotizacionClienteRecurso(string keyCotizacionCliente)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionClienteRecurso?CodCotizacionCliente={cipherService.Decrypt(keyCotizacionCliente)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<CotizacionClienteRecursoIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => {
                                x.KeyCotizacionCliente = cipherService.Encrypt(x.CodCotizacionCliente.ToString());
                                x.KeyRecurso = cipherService.Encrypt(x.CodRecurso.ToString());
                                x.CodCotizacionCliente = 0;
                                //x.CodRecurso = 0;
                            });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ListarCotizacionClienteRecursoAsignados(string keyRecurso, bool vigente)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionClienteRecurso/Asignados?CodRecurso={cipherService.Decrypt(keyRecurso)}&Vigente={vigente}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<CotizacionClienteRecursoAsignadoModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            //data.Respuesta.ToList().ForEach(x => {
                            //    x.KeyFrenteCliente = cipherService.Encrypt(x.CodFrenteCliente.ToString());
                            //    x.KeyRecurso = cipherService.Encrypt(x.CodRecurso.ToString());
                            //    x.CodFrenteCliente = 0;
                            //    x.CodRecurso = 0;
                            //});
                            return JsonOk(data.Respuesta);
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
        #endregion
        #region "Cotizacion Cliente Concepto"
        [HttpGet]
        public async Task<IActionResult> ListarCotizacionClienteConcepto(string keyCotizacionCliente)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/CotizacionClienteConcepto?CodCotizacionCliente={cipherService.Decrypt(keyCotizacionCliente)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<CotizacionClienteConceptoIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => {
                                x.KeyCotizacionCliente = cipherService.Encrypt(x.CodCotizacionCliente.ToString());
                                x.KeyConcepto = x.CodConcepto.ToString();//cipherService.Encrypt(x.CodConcepto.ToString());
                                x.CodCotizacionCliente = 0;
                                //x.CodConcepto = 0;
                            });
                            return JsonOk(data.Respuesta);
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
        #endregion
        #region "Tipo Tareo"
        [HttpGet]
        public async Task<IActionResult> ListarTipoTareo()
        {
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/TipoTareo"))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<TipoTareoModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        return JsonOk(data.Respuesta);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
        #region "Valorizacion Adjunto"
        [HttpGet]
        public async Task<IActionResult> ListarValorizacionAdjunto(string keyValorizacion)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/ValorizacionAdjunto?CodValorizacion={cipherService.Decrypt(keyValorizacion)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<ValorizacionAdjuntoModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x =>
                            {
                                x.Key = cipherService.Encrypt(x.CodValorizacionAdjunto.ToString());
                                if (!string.IsNullOrEmpty(x.Ruta))
                                    x.Ruta = $"{Constantes.TipoRutaArchivo.VALORIZACION}/{x.CodValorizacion}&{Path.GetFileName(x.Ruta)}";
                                x.CodValorizacion = 0;
                            });
                            return JsonOk(data.Respuesta);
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
        #endregion
        #region "Concepto"
        [HttpGet]
        public async Task<IActionResult> ListarConcepto(string concepto)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Concepto?Concepto={HttpUtility.UrlEncode(concepto)}&Usuario={GetCurrentUserLogin()}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<IEnumerable<ConceptoIndexViewModel>>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.ToList().ForEach(x => x.Key = cipherService.Encrypt(x.CodConcepto.ToString()));
                            //mantener ultimo filtro
                            SetSesion<dynamic>(Constantes.VariablesSesion.CONCEPTO, new { concepto });
                            return JsonOk(data.Respuesta);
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
        [HttpGet]
        public async Task<IActionResult> ObtenerConceptoPorId(string id)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Concepto/{cipherService.Decrypt(id)}"))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<ConceptoModel>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            data.Respuesta.Key = id;
                            return JsonOk(data.Respuesta);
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
        public async Task<IActionResult> AgregarConcepto(ConceptoModel model)
        {
            try
            {
                model.UsuarioCreacion = GetCurrentUserLogin();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.PostAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Concepto", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                    {
                        var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                        {
                            var msg = "Registro creado correctamente.";
                            SetTempMessage(msg);
                            return JsonOk(msg);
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
        [HttpPut]
        public async Task<IActionResult> ActualizarConcepto(ConceptoModel model)
        {
            model.UsuarioModificacion = GetCurrentUserLogin();
            model.CodConcepto = int.Parse(cipherService.Decrypt(model.Key));
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PutAsync($"{Constantes.UrlServicios.API_TAREO}/v1/Concepto", new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json")))
                {
                    var data = JsonSerializer.Deserialize<APIMessage<long>>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (data.Header.Codigo.Equals(HeaderEnum.Correcto.ToString()))
                    {
                        var msg = "Registro actualizado correctamente.";
                        SetTempMessage(msg);
                        return JsonOk(msg);
                    }
                    else
                        return JsonError(data.Header.Descripcion);
                }
            }
        }
        #endregion
    }
}
