using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Infrastructure;
using Tareo.Infrastructure.Enum;

namespace Tareo.Business.Base
{
    public class BaseBusiness
    {
        protected HeaderDTO HeaderOk()
        {
            return new HeaderDTO { Codigo = HeaderEnum.Correcto.ToString(), Descripcion = Constantes.Mensajes.ACCION_OK };
        }
        protected HeaderDTO HeaderError(string error)
        {
            //LogHelper.Write(error);
            return new HeaderDTO { Codigo = HeaderEnum.Incorrecto.ToString(), Descripcion = "API: " + error };
        }

        protected HeaderDTO HeaderError(Exception error)
        {
            //LogHelper.Write(error);
            //LogHelper.Write(error.StackTrace);
            return new HeaderDTO { Codigo = HeaderEnum.Incorrecto.ToString(), Descripcion = "API: " + error.Message };
        }
        protected HeaderDTO HeaderInconsistencias(string mensaje)
        {
            return new HeaderDTO { Codigo = HeaderEnum.Inconsistencia.ToString(), Descripcion = mensaje };
        }
    }
}
