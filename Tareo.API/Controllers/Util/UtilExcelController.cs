using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Reporte;
using Tareo.Business.Interfaces.Util;

namespace Tareo.API.Controllers.Util
{
    [Route("v1/[controller]")]
    [ApiController]
    public class UtilExcelController : ControllerBase
    {
        private readonly IUtilExcelBusiness utilExcelBusiness;
        public UtilExcelController(IUtilExcelBusiness utilExcelBusiness)
        {
            this.utilExcelBusiness = utilExcelBusiness;
        }
        [HttpPost]
        [Route("ReporteValorizacion")]
        public ResponseDTO<string> ReporteValorizacion(FiltroReporteValorizacionDTO request)
        {
            return utilExcelBusiness.ReporteValorizacion(request);
        }
        [HttpPost]
        [Route("ReporteTareo")]
        public ResponseDTO<string> ReporteTareo(FiltroReporteTareoDTO request)
        {
            return utilExcelBusiness.ReporteTareo(request);
        }
    }
}
