using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Item;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class ItemBusiness : BaseBusiness, IItemBusiness
    {
        private readonly IItemRepository itemRepository;
        public ItemBusiness(IItemRepository itemRepository)
        {
            this.itemRepository = itemRepository;
        }
        public ResponseDTO<IEnumerable<ItemDTO>> ListarPorTipo(string tipo, object filtro)
        {
            var response = new ResponseDTO<IEnumerable<ItemDTO>>();
            try
            {
                response.Respuesta = itemRepository.ListarPorTipo(tipo, filtro)
                    .Select(x => BusinessHelper.MapEntity<Item, ItemDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
    }
}
