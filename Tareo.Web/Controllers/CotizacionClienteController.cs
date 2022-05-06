using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.CotizacionCliente;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class CotizacionClienteController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.COTIZACION_CLIENTE);
            return View();
        }
        public IActionResult Create()
        {
            var model = new CotizacionClienteViewModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new CotizacionClienteViewModel();
            model.Key = id;
            return View(model);
        }
        #region "Vistas Parciales"
        public IActionResult _RegistroRecurso()
        {
            return PartialView();
        }
        public IActionResult _RegistroConcepto()
        {
            return PartialView();
        }
        #endregion
    }
}
