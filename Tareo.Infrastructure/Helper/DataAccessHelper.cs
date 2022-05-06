using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Infrastructure.Helper
{
    public static class DataAccessHelper
    {
        public static int ToInt32(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value) || obj.ToString() == "null" || obj.ToString() == null) ? 0 : Convert.ToInt32(obj.ToString());
        }
        public static int? ToInt32Null(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value) || obj.ToString() == "null" || obj.ToString() == null) ? null : Convert.ToInt32(obj.ToString());
        }
        public static DateTime? ToDateTimeNull(object obj)
        {
            if (obj == null || obj == DBNull.Value || obj.ToString() == "null" || obj.ToString() == null) return null; else return Convert.ToDateTime(obj);
        }
        public static DateTime ToDateTime(object obj)
        {
            if (obj == null || obj == DBNull.Value || obj.ToString() == "null" || obj.ToString() == null) return DateTime.MinValue; else return Convert.ToDateTime(obj);
        }
        public static double? ToDoubleNull(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value) || obj.ToString() == "null" || obj.ToString() == null) ? (double?)null : Convert.ToDouble(obj.ToString());
        }
        public static double ToDouble(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value) || obj.ToString() == "null" || obj.ToString() == null) ? 0 : Convert.ToDouble(obj.ToString());
        }
        public static bool ToBool(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value) || obj.ToString() == "null" || obj.ToString() == null) ? false : Convert.ToBoolean(obj.ToString());
        }
        public static bool? ToBoolNull(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value) || obj.ToString() == "null" || obj.ToString() == null) ? null : Convert.ToBoolean(obj.ToString());
        }
    }
}
