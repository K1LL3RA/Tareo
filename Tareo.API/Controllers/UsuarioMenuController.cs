using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities.UsuarioMenu;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class UsuarioMenuController : ControllerBase
    {
        private readonly IUsuarioMenuBusiness usuarioMenuBusiness;
        public UsuarioMenuController(IUsuarioMenuBusiness usuarioMenuBusiness)
        {
            this.usuarioMenuBusiness = usuarioMenuBusiness;
        }
        [HttpGet]
        public UsuarioMenuSimpleConsultaRespuestaDTO ListarPor([FromQuery]UsuarioMenuDTO request)
        {
            return usuarioMenuBusiness.ListarPor(request);
        }
    }
}
