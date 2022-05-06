using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class TareoController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.CLIENTE);
            return View();
        }
        #region "Vistas Parciales"
        public IActionResult _Valorizacion()
        {
            return PartialView();
        }
        public IActionResult _Concepto()
        {
            return PartialView();
        }
        #endregion
    }
}
