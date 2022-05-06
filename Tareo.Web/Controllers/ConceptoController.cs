using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Infrastructure;
using Tareo.Web.Controllers.Base;
using Tareo.Web.Models.Concepto;

namespace Tareo.Web.Controllers
{
    [SessionCheck]
    public class ConceptoController : BaseSesionController
    {
        public IActionResult Index()
        {
            TempData["sesion"] = GetSesion<dynamic>(Constantes.VariablesSesion.CONCEPTO);
            return View();
        }
        public IActionResult Create()
        {
            var model = new ConceptoModel();
            return View(model);
        }
        public IActionResult Edit(string id)
        {
            var model = new ConceptoModel();
            model.Key = id;
            return View(model);
        }
    }
}
