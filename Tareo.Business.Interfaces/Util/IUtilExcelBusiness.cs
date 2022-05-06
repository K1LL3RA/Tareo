using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Reporte;

namespace Tareo.Business.Interfaces.Util
{
    public interface IUtilExcelBusiness
    {
        ResponseDTO<string> ReporteValorizacion(FiltroReporteValorizacionDTO request);
        ResponseDTO<string> ReporteTareo(FiltroReporteTareoDTO request);
    }
}
