using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.FrenteCliente;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class FrenteClienteController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.FRENTE_CLIENTE);
            return View();
        }
        public IActionResult Create()
        {
            var model = new FrenteClienteViewModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new FrenteClienteViewModel();
            model.Key = id;
            return View(model);
        }
    }
}
