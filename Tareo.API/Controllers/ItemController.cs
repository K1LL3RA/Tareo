using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Item;
using Tareo.Business.Interfaces;

namespace Tareo.API.Controllers
{
    [Route("v1/[controller]")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private readonly IItemBusiness itemBusiness;
        public ItemController(IItemBusiness itemBusiness)
        {
            this.itemBusiness = itemBusiness;
        }
        [HttpGet]
        public ResponseDTO<IEnumerable<ItemDTO>> ListarPorTipo(string tipo, string filtro)
        {
            return itemBusiness.ListarPorTipo(tipo, filtro);
        }
    }
}
