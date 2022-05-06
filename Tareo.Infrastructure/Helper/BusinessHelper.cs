using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Infrastructure.Helper
{
    public static class BusinessHelper
    {
        public static U MapEntity<T, U>(T source) where U : new()
        {
            U retval = default;
            if (source != null)
            {
                retval = new U();
                foreach (var property in typeof(U).GetProperties())
                {
                    if (property.PropertyType.Namespace.Equals("System"))
                    {
                        property.SetValue(retval, GetValueEntity(property.Name, source));
                    }
                }
            }
            return retval;
        }

        public static object GetValueEntity(string fieldName, object entity)
        {
            object retval = null;
            if (entity != null)
            {
                var properties = entity.GetType().GetProperties();
                var property = properties.FirstOrDefault(x => x.PropertyType.Namespace == "System" && x.Name.Replace("_", "").ToUpper() == fieldName.Replace("_", "").ToUpper());
                if (property != null)
                    retval = property.GetValue(entity, null);
                else
                    foreach (var x in properties.Where(x => x.PropertyType.Namespace != "System"))
                    {
                        retval = GetValueEntity(fieldName, x.GetValue(entity, null));
                        if (retval != null)
                            break;
                    };
            }
            return retval;
        }
    }
}
