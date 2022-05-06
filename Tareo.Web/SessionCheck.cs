using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;

namespace Tareo.Web
{
    public class SessionCheck : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            if (session == null || session.Get(Constantes.VariablesSesion.USUARIO_LOGIN) == null)
            {
                var esApiClient = filterContext.HttpContext.Request.RouteValues.Values.Any(x => x.ToString() == "ApiClient");
                if (esApiClient)
                {
                    filterContext.Result = new JsonResult(new { Success = false, Message = "Su sesión finalizó, por favor inicie sesión nuevamente.", Data = "" });
                }
                else
                {
                    filterContext.Result = new RedirectToRouteResult(
                                        new RouteValueDictionary(new { action = "login", controller = "login", arg = filterContext.HttpContext.Request.Path.Value }));
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}
