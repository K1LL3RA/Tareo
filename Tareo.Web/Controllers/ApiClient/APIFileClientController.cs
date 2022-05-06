using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;

namespace Tareo.Web.Controllers.ApiClient
{
    public class APIFileClientController : Controller
    {
        public IActionResult Index(int tipo, string id, string iframe)
        {
            try
            {
                string rutaRaiz = null;
                rutaRaiz = tipo switch
                {
                    Constantes.TipoRutaArchivo.COTIZACION => Constantes.RutaArchivos.COTIZACION,
                    Constantes.TipoRutaArchivo.VALORIZACION => Constantes.RutaArchivos.VALORIZACION,
                    _ => "xd"
                };
                id.Split("&").ToList().ForEach(x =>
                {
                    rutaRaiz = System.IO.Path.Combine(rutaRaiz, x);
                });
                if (!System.IO.File.Exists(rutaRaiz))
                    throw new Exception("No se pudo encontrar el archivo, por favor comunicarse con su contacto de OCA Global.");
                var extensiones = new Dictionary<string, string>
            {
                {".txt", "text/plain"},
                {".pdf", "application/pdf"},
                {".doc", "application/vnd.ms-word"},
                {".docx", "application/vnd.ms-word"},
                {".xls", "application/vnd.ms-excel"},
                {".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"},
                {".png", "image/png"},
                {".jpg", "image/jpeg"},
                {".jpeg", "image/jpeg"},
                {".gif", "image/gif"},
                {".csv", "text/csv"}
            };
                var extension = extensiones.SingleOrDefault(x => x.Key == System.IO.Path.GetExtension(rutaRaiz).ToLower()).Value;
                if (extension == null)
                    extension = "application/octet-stream";
                if (iframe != null)
                    return File(System.IO.File.ReadAllBytes(rutaRaiz), extension);
                else
                    return File(System.IO.File.ReadAllBytes(rutaRaiz), extension, System.IO.Path.GetFileName(rutaRaiz));
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
    }
}
