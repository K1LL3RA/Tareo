using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.Valorizacion;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class ValorizacionController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.VALORIZACION);
            return View();
        }
        public IActionResult Create()
        {
            var model = new ValorizacionViewModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new ValorizacionViewModel();
            model.Key = id;
            return View(model);
        }
        #region "Vistas parciales"
        public IActionResult _RegistroAdjunto()
        {
            return PartialView();
        }
        #endregion
    }
}
