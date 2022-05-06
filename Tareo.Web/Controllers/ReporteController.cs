using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Controllers
{
    public class ReporteController : Controller
    {
        public IActionResult Valorizacion()
        {
            return View();
        }
        public IActionResult Tareo()
        {
            return View();
        }
    }
}
