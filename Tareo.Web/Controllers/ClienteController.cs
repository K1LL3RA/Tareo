using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.Cliente;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class ClienteController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.CLIENTE);
            return View();
        }
        public IActionResult Create()
        {
            var model = new ClienteViewModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new ClienteViewModel();
            model.Key = id;
            return View(model);
        }
        #region "Vistas Parciales"
        public IActionResult _RegistroUnidad()
        {
            return PartialView();
        }
        #endregion
    }
}
