using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Tareo.Web.Controllers.Base
{
    public class BaseController : Controller
    {
        protected void SetSesion<T>(string key, T value)
        {
            HttpContext.Session.SetString(key, JsonSerializer.Serialize(value));
        }
        protected JsonResult JsonOk(object data)
        {
            return Json(new { Success = true, Message = "Correcto", Data = data });
        }
        protected JsonResult JsonError(string error)
        {
            return Json(new { Success = false, Message = error, Data = "" });
        }
    }
}
