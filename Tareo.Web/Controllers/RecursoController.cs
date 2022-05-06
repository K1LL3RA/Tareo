using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.Recurso;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class RecursoController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.RECURSO);
            return View();
        }
        public IActionResult Create()
        {
            var model = new RecursoViewModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new RecursoViewModel();
            model.Key = id;
            return View(model);
        }
        #region "Vistas Parciales"
        public IActionResult _Busqueda()
        {
            return PartialView();
        }
        #endregion
    }
}
