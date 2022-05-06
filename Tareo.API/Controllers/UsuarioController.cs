using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities.Usuario;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioBusiness usuarioBusiness;
        public UsuarioController(IUsuarioBusiness usuarioBusiness)
        {
            this.usuarioBusiness = usuarioBusiness;
        }
        [HttpPost]
        [Route("login")]
        public UsuarioConsultaRespuestaDTO ObtenerUsuarioLogin(UsuarioDTO request)
        {
            return usuarioBusiness.ObtenerUsuarioLogin(request);
        }
    }
}
