using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.CargoRecurso;
using Tareo.Web.Models.ContratoCliente;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class ContratoClienteController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.CONTRATO_CLIENTE);
            return View();
        }
        public IActionResult Create()
        {
            var model = new ContratoClienteViewModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new ContratoClienteViewModel();
            model.Key = id;
            return View(model);
        }
        #region "Vistas Parciales"
        public IActionResult _RegistroCargoRecurso()
        {
            return PartialView();
        }
        #endregion
    }
}
