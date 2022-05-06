using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using A = DocumentFormat.OpenXml.Drawing;
using Xdr = DocumentFormat.OpenXml.Drawing.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Reporte;
using Tareo.Business.Interfaces.Util;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Entities.Reporte;
using Tareo.DataAccess.Interfaces;
using Tareo.DataAccess.Interfaces.Reporte;
using Tareo.Infrastructure;
using System.Drawing.Imaging;

namespace Tareo.Business.Util
{
    public class UtilExcelBusiness : BaseBusiness, IUtilExcelBusiness
    {
        private readonly IClienteRepository clienteRepository;
        private readonly IFrenteClienteRepository frenteClienteRepository;
        private readonly ICotizacionClienteRepository cotizacionClienteRepository;
        private readonly IReporteValorizacionRepository reporteValorizacionRepository;
        private readonly IReporteTareoRepository reporteTareoRepository;
        private readonly IValorizacionRepository valorizacionRepository;
        private const string Celdas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private enum EstiloCelda { Defecto, Titulo1, Contenido1, Titulo3, Contenido2, Moneda, Facturable, NoFacturable, Valorizado, Moneda2 };
        public UtilExcelBusiness(IClienteRepository clienteRepository, IFrenteClienteRepository frenteClienteRepository,
            ICotizacionClienteRepository cotizacionClienteRepository, IReporteValorizacionRepository reporteValorizacionRepository,
            IReporteTareoRepository reporteTareoRepository, IValorizacionRepository valorizacionRepository)
        {
            this.clienteRepository = clienteRepository;
            this.frenteClienteRepository = frenteClienteRepository;
            this.cotizacionClienteRepository = cotizacionClienteRepository;
            this.reporteValorizacionRepository = reporteValorizacionRepository;
            this.reporteTareoRepository = reporteTareoRepository;
            this.valorizacionRepository = valorizacionRepository;
        }

        public ResponseDTO<string> ReporteTareo(FiltroReporteTareoDTO request)
        {
            var response = new ResponseDTO<string>();
            try
            {
                //var fechaFin = DateTime.Now;
                //var fechaInicio = new DateTime(int.Parse(request.Periodo.Split("/")[1]), int.Parse(request.Periodo.Split("/")[0]), 1);
                //if (fechaInicio.Year != fechaFin.Year || fechaInicio.Month != fechaFin.Month)
                //    fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
                var cliente = clienteRepository.ObtenerPorId(request.CodCliente);
                var fechaFin = request.FechaHasta;
                var fechaInicio = request.FechaDesde;
                var tareos = reporteTareoRepository.ListarTareos(new FiltroReporteTareo
                {
                    Cod_Cliente = request.CodCliente,
                    Cod_Unidad_Cliente = request.CodUnidadCliente,
                    Cod_Frente_Cliente = request.CodFrenteCliente,
                    Cod_Cotizacion_Cliente = request.CodCotizacionCliente,
                    Cod_Tipo_Recurso = request.CodTipoRecurso,
                    Fecha_Inicio = fechaInicio,
                    Fecha_Termino = fechaFin
                });
                var archivo = Path.Combine(Constantes.RutaArchivos.TEMPORAL, $"Tareo_{DateTime.Now:yyyyMMddhhmmss}.xlsx");
                using (var xlsx = SpreadsheetDocument.Create(archivo, SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart wbp = xlsx.AddWorkbookPart();
                    WorksheetPart wsp = wbp.AddNewPart<WorksheetPart>();
                    Workbook wb = new();
                    SheetData sd = new();
                    Worksheet ws = new();
                    if (tareos.Any())
                    {
                        int totalDias = (fechaFin - fechaInicio).Days;
                        Columns columns = new();
                        columns.Append(new Column() { Min = 1, Max = 2, Width = 3.5, CustomWidth = true, BestFit = true });
                        columns.Append(new Column() { Min = 3, Max = 4, Width = 30, CustomWidth = true, BestFit = true });
                        columns.Append(new Column() { Min = 5, Max = (uint)(5 + (totalDias < 13 ? 13 : totalDias)), Width = 3.5, CustomWidth = true, BestFit = true });
                        ws.Append(columns);
                        //Data del excel
                        uint rowIndex = 2;
                        MergeCells merge = new();
                        Row row = null;
                        //Leyenda
                        row = new Row { RowIndex = rowIndex };
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Facturable, DataType = CellValues.String, CellReference = $"E{rowIndex}", CellValue = new CellValue("Facturable") });
                        CombinarCeldas(merge, row, rowIndex, 4, "E", (uint)EstiloCelda.Facturable);
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.NoFacturable, DataType = CellValues.String, CellReference = $"J{rowIndex}", CellValue = new CellValue("No Facturable") });
                        CombinarCeldas(merge, row, rowIndex, 4, "J", (uint)EstiloCelda.NoFacturable);
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Valorizado, DataType = CellValues.String, CellReference = $"O{rowIndex}", CellValue = new CellValue("Valorizado") });
                        CombinarCeldas(merge, row, rowIndex, 4, "O", (uint)EstiloCelda.Valorizado);
                        sd.Append(row);
                        //CABECERAS
                        tareos.Select(x => new { x.Cod_Frente_Cliente, x.Frente_Cliente, x.Cod_Unidad_Cliente, x.Unidad_Cliente }).Distinct().ToList()
                            .ForEach(unidad =>
                            {
                                rowIndex += 2;
                                //Cabecera de Meses
                                row = new Row { RowIndex = rowIndex, Height = 25, CustomHeight = true };
                                row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue($"{unidad.Unidad_Cliente} - {unidad.Frente_Cliente}") });
                                CombinarCeldas(merge, row, rowIndex, 3, "B", (uint)EstiloCelda.Titulo3);
                                DateTime fechaIniCab = fechaInicio, fechaFinCab;
                                string celdaInicial = "E", celdaAuxiliar = "";
                                int cantidadCeldasCombinadas, indiceCelda, numeroItem = 0; ;
                                List<int> diasMes = new();
                                List<string> diasSemana = new();
                                do
                                {
                                    fechaFinCab = fechaFin;
                                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"{celdaAuxiliar}{celdaInicial}{rowIndex}", CellValue = new CellValue(fechaIniCab.ToString("MMMM", CultureInfo.CreateSpecificCulture("es-ES")).ToUpper()) });
                                    if (!fechaIniCab.ToString("yyyyMM").Equals(fechaFinCab.ToString("yyyyMM")))
                                    {
                                        fechaFinCab = new DateTime(fechaIniCab.Year, fechaIniCab.Month, 1).AddMonths(1).AddDays(-1);
                                    }
                                    cantidadCeldasCombinadas = (fechaFinCab - fechaIniCab).Days + 1;
                                    CombinarCeldas(merge, row, rowIndex, cantidadCeldasCombinadas, celdaAuxiliar + celdaInicial, 3);
                                    for (var fecha = fechaIniCab; fecha <= fechaFinCab; fecha = fecha.AddDays(1))
                                    {
                                        diasMes.Add(fecha.Day);
                                        diasSemana.Add(fecha.ToString("ddd", CultureInfo.CreateSpecificCulture("es-ES")).Substring(0, 1).ToUpper());
                                    }
                                    fechaIniCab = fechaFinCab.AddDays(1);
                                    indiceCelda = Celdas.IndexOf(celdaInicial);
                                    if (Celdas.Length < indiceCelda + cantidadCeldasCombinadas + 1)
                                    {
                                        cantidadCeldasCombinadas -= Celdas.Length - indiceCelda;
                                        celdaAuxiliar = Celdas.Substring(celdaAuxiliar == "" ? 0 : Celdas.IndexOf(celdaAuxiliar) + 1, 1);
                                        celdaInicial = Celdas.Substring(cantidadCeldasCombinadas, 1);
                                    }
                                    else
                                        celdaInicial = Celdas.Substring(indiceCelda + cantidadCeldasCombinadas, 1);
                                } while (!fechaFin.ToString("yyyyMM").Equals(fechaFinCab.ToString("yyyyMM")));
                                sd.Append(row);
                                //Cabecera titulos de items
                                rowIndex++;
                                row = new Row { RowIndex = rowIndex };
                                row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("Nº") });
                                row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"C{rowIndex}", CellValue = new CellValue("NOMBRES Y APELLIDOS") });
                                row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("CARGO") });
                                //Cabecera de dias del mes
                                var row2 = new Row { RowIndex = rowIndex + 1 };
                                row2.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"B{rowIndex + 1}" });
                                row2.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"C{rowIndex + 1}" });
                                row2.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"D{rowIndex + 1}" });
                                celdaInicial = "E";
                                celdaAuxiliar = "";
                                for (int i = 0; i < diasMes.Count; i++)
                                {
                                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.Number, CellReference = $"{celdaAuxiliar}{celdaInicial}{rowIndex}", CellValue = new CellValue(diasMes[i]) });
                                    row2.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"{celdaAuxiliar}{celdaInicial}{rowIndex + 1}", CellValue = new CellValue(diasSemana[i]) });
                                    indiceCelda = Celdas.IndexOf(celdaInicial);
                                    if (Celdas.Length < indiceCelda + 2)
                                    {
                                        celdaAuxiliar = Celdas.Substring(celdaAuxiliar == "" ? 0 : Celdas.IndexOf(celdaAuxiliar) + 1, 1);
                                        celdaInicial = Celdas.Substring(0, 1);
                                    }
                                    else
                                        celdaInicial = Celdas.Substring(indiceCelda + 1, 1);
                                }
                                sd.Append(row);
                                sd.Append(row2);
                                merge.Append(new MergeCell() { Reference = new StringValue($"B{rowIndex}:B{rowIndex + 1}") });
                                merge.Append(new MergeCell() { Reference = new StringValue($"C{rowIndex}:C{rowIndex + 1}") });
                                merge.Append(new MergeCell() { Reference = new StringValue($"D{rowIndex}:D{rowIndex + 1}") });
                                //datos
                                rowIndex++;
                                tareos.Where(t => t.Cod_Frente_Cliente == unidad.Cod_Frente_Cliente && t.Cod_Unidad_Cliente == unidad.Cod_Unidad_Cliente)
                                .Select(r => new { r.Cod_Recurso, r.Nombres, r.Cargo_Recurso }).Distinct().ToList()
                                .ForEach(recurso =>
                                {
                                    rowIndex++;
                                    numeroItem++;
                                    row = new Row { RowIndex = rowIndex };
                                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.Number, CellReference = $"B{rowIndex}", CellValue = new CellValue(numeroItem) });
                                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"C{rowIndex}", CellValue = new CellValue(recurso.Nombres) });
                                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue(recurso.Cargo_Recurso) });
                                    celdaInicial = "E";
                                    celdaAuxiliar = "";
                                    for (var fecha = fechaInicio; fecha <= fechaFin; fecha = fecha.AddDays(1))
                                    {
                                        var tareo = tareos.SingleOrDefault(t => t.Cod_Recurso == recurso.Cod_Recurso && t.Fecha == fecha);
                                        row.Append(new Cell { StyleIndex = tareo == null ? (uint)EstiloCelda.Contenido1 : (tareo.Cod_Valorizacion > 0 ? (uint)EstiloCelda.Valorizado : (tareo.Facturable ? (uint)EstiloCelda.Facturable : (uint)EstiloCelda.NoFacturable)), DataType = CellValues.String, CellReference = $"{celdaAuxiliar}{celdaInicial}{rowIndex}", CellValue = new CellValue(tareo?.Cod_Tipo_Tareo) });
                                        indiceCelda = Celdas.IndexOf(celdaInicial);
                                        if (Celdas.Length < indiceCelda + 2)
                                        {
                                            celdaAuxiliar = Celdas.Substring(celdaAuxiliar == "" ? 0 : Celdas.IndexOf(celdaAuxiliar) + 1, 1);
                                            celdaInicial = Celdas.Substring(0, 1);
                                        }
                                        else
                                            celdaInicial = Celdas.Substring(indiceCelda + 1, 1);
                                    }
                                    sd.Append(row);
                                });
                            });
                        //guardamos el archivo
                        ws.Append(sd);
                        wsp.Worksheet = ws;
                        wsp.Worksheet.InsertAfter(merge, wsp.Worksheet.Elements<SheetData>().First());
                    }
                    else
                    {
                        var row = new Row() { RowIndex = 1 };
                        row.Append(new Cell { StyleIndex = 1, DataType = CellValues.String, CellReference = $"A1", CellValue = new CellValue("SIN DATOS") });
                        sd.Append(row);
                        ws.Append(sd);
                        wsp.Worksheet = ws;
                    }
                    //wsp.Worksheet.Save();
                    Sheets sheets = new();
                    Sheet sheet = new()
                    {
                        Name = $"Tareo {fechaInicio.ToString("MMMM", CultureInfo.CreateSpecificCulture("es-ES"))}",
                        SheetId = 1,
                        Id = wbp.GetIdOfPart(wsp)
                    };
                    sheets.Append(sheet);
                    wb.Append(sheets);
                    xlsx.WorkbookPart.Workbook = wb;
                    //Estilo del documento
                    AddStyleSheet(xlsx);
                    xlsx.WorkbookPart.Workbook.Save();
                    xlsx.Close();
                }
                response.Respuesta = archivo;
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
        public ResponseDTO<string> ReporteValorizacion(FiltroReporteValorizacionDTO request)
        {
            var response = new ResponseDTO<string>();
            try
            {
                //var fechaFin = DateTime.Now;
                //var fechaInicio = new DateTime(int.Parse(request.Periodo.Split("/")[1]), int.Parse(request.Periodo.Split("/")[0]), 1);
                //if (fechaInicio.Year != fechaFin.Year || fechaInicio.Month != fechaFin.Month)
                //    fechaFin = fechaInicio.AddMonths(1).AddDays(-1);
                var valorizacion = valorizacionRepository.ObtenerPorId(request.CodValorizacion);
                var fechaInicio = valorizacion.Fecha_Inicio;
                var fechaFin = valorizacion.Fecha_Termino;
                var cliente = clienteRepository.ObtenerPorId(request.CodCliente);
                var cotizacion = cotizacionClienteRepository.ObtenerPorId(request.CodCotizacionCliente);
                var recursos = reporteValorizacionRepository.ListarRecursos(new Valorizacion { Cod_Cotizacion_Cliente = request.CodCotizacionCliente, Cod_Valorizacion = request.CodValorizacion });
                var archivo = Path.Combine(Constantes.RutaArchivos.TEMPORAL, $"Valorizacion_{DateTime.Now:yyyyMMddhhmmss}.xlsx");
                using (var xlsx = SpreadsheetDocument.Create(archivo, SpreadsheetDocumentType.Workbook))
                {
                    WorkbookPart wbp = xlsx.AddWorkbookPart();
                    WorksheetPart wsp = wbp.AddNewPart<WorksheetPart>();
                    Workbook wb = new();
                    SheetData sd = new();
                    Worksheet ws = new();
                    Columns columns = new();
                    columns.Append(new Column() { Min = 1, Max = 1, Width = 3, CustomWidth = true, BestFit = true });
                    columns.Append(new Column() { Min = 3, Max = 3, Width = 35, CustomWidth = true, BestFit = true });
                    columns.Append(new Column() { Min = 5, Max = 11, Width = 16, CustomWidth = true, BestFit = true });
                    columns.Append(new Column() { Min = 12, Max = 12, Width = 26, CustomWidth = true, BestFit = true });
                    ws.Append(columns);
                    //Data del excel
                    uint rowIndex = 2;
                    var row = new Row
                    {
                        Height = 40,
                        CustomHeight = true,
                        RowIndex = rowIndex
                    };
                    MergeCells merge = new();
                    //titulo
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("ESTADO DE PAGO No :") });
                    CombinarCeldas(merge, row, rowIndex, 9, "D", (uint)EstiloCelda.Titulo1);
                    sd.Append(row);
                    //codigo de documento
                    rowIndex = 4;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("CÓDIGO DE DOCUMENTO :") });
                    CombinarCeldas(merge, row, rowIndex, 5, "B", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("") });
                    CombinarCeldas(merge, row, rowIndex, 6, "G", (uint)EstiloCelda.Titulo3);
                    sd.Append(row);
                    //consulto contratista
                    rowIndex = 5;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("CONSULTOR O CONTRATISTA :") });
                    CombinarCeldas(merge, row, rowIndex, 5, "B", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("OCA GLOBAL") });
                    CombinarCeldas(merge, row, rowIndex, 6, "G", (uint)EstiloCelda.Titulo3);
                    sd.Append(row);
                    //contrato
                    rowIndex = 7;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("CONTRATO") });
                    CombinarCeldas(merge, row, rowIndex, 9, "B", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("ESTADO DE PAGO") });
                    CombinarCeldas(merge, row, rowIndex, 2, "K", (uint)EstiloCelda.Titulo3);
                    sd.Append(row);
                    rowIndex = 8;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("Número de Orden de Compra:") });
                    CombinarCeldas(merge, row, rowIndex, 2, "B", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("-") });
                    CombinarCeldas(merge, row, rowIndex, 3, "D", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue($"CLIENTE: {cliente.Razon_Social}") });
                    CombinarCeldas(merge, row, rowIndex, 4, "G", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("Número:") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"L{rowIndex}", CellValue = new CellValue("1") });
                    sd.Append(row);
                    rowIndex = 9;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("Monto Original:") });
                    CombinarCeldas(merge, row, rowIndex, 2, "B", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("-") });
                    CombinarCeldas(merge, row, rowIndex, 3, "D", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue($"SERVICIO: {cotizacion.Descripcion}") });
                    CombinarCeldas(merge, row, rowIndex, 4, "G", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("Fecha:") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"L{rowIndex}", CellValue = new CellValue(DateTime.Now.ToString("dd/MM/yyyy")) });
                    sd.Append(row);
                    rowIndex = 10;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("Monto de Adicional Aprobado:") });
                    CombinarCeldas(merge, row, rowIndex, 2, "B", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("-") });
                    CombinarCeldas(merge, row, rowIndex, 3, "D", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("-") });
                    CombinarCeldas(merge, row, rowIndex, 4, "G", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("Periodo:") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"L{rowIndex}", CellValue = new CellValue($"Del {fechaInicio:dd/MM/yyyy} al {fechaFin:dd/MM/yyyy}") });
                    sd.Append(row);
                    //cabecera de item
                    rowIndex = 12;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("ÍTEM") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"C{rowIndex}", CellValue = new CellValue("DESCRIPCIÓN") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("PRESUPUESTO") });
                    CombinarCeldas(merge, row, rowIndex, 3, "D", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("ACUMULADO ANTERIOR") });
                    CombinarCeldas(merge, row, rowIndex, 2, "G", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"I{rowIndex}", CellValue = new CellValue("PERIODO ACTUAL") });
                    CombinarCeldas(merge, row, rowIndex, 2, "I", (uint)EstiloCelda.Contenido2);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("TOTAL A LA FECHA") });
                    CombinarCeldas(merge, row, rowIndex, 2, "K", (uint)EstiloCelda.Titulo3);
                    sd.Append(row);
                    merge.Append(new MergeCell() { Reference = new StringValue($"B{rowIndex}:B{rowIndex + 1}") });
                    merge.Append(new MergeCell() { Reference = new StringValue($"C{rowIndex}:C{rowIndex + 1}") });
                    rowIndex = 13;
                    row = new Row { RowIndex = rowIndex, Height = 30, CustomHeight = true };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"B{rowIndex}" });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"C{rowIndex}" });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("UND") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"E{rowIndex}", CellValue = new CellValue($"CANTIDAD{Environment.NewLine}(MESES)") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"F{rowIndex}", CellValue = new CellValue("PRECIO UNITARIO") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("CANTIDAD") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"H{rowIndex}", CellValue = new CellValue("MONTO") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"I{rowIndex}", CellValue = new CellValue("CANTIDAD") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"J{rowIndex}", CellValue = new CellValue("MONTO") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("CANTIDAD") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"L{rowIndex}", CellValue = new CellValue("MONTO") });
                    sd.Append(row);
                    //Recursos
                    var tipos = recursos.Select(x => new { x.Cod_Agrupador_Tipo_Concepto, x.Agrupador_Tipo_Concepto }).Distinct();
                    int contadorItem = 0, contadorSubItem;
                    double montoTotalAnterior = 0, montoTotalActual = 0, montoTotal = 0, factorCantidadActul, factorCantidadAnterior;
                    tipos.ToList().ForEach(x =>
                    {
                        contadorItem++;
                        rowIndex++;
                        row = new Row { RowIndex = rowIndex };
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue($"{contadorItem.ToString().PadLeft(2, '0')}.00") });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"C{rowIndex}", CellValue = new CellValue(x.Agrupador_Tipo_Concepto) });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"D{rowIndex}" });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"E{rowIndex}" });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"F{rowIndex}" });
                        //CombinarCeldas(merge, row, rowIndex, 4, "C", (uint)EstiloCelda.Titulo3);
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("") });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"H{rowIndex}" });
                        //CombinarCeldas(merge, row, rowIndex, 2, "G", (uint)EstiloCelda.Titulo3);
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.String, CellReference = $"I{rowIndex}", CellValue = new CellValue("") });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, CellReference = $"J{rowIndex}" });
                        //CombinarCeldas(merge, row, rowIndex, 2, "I", (uint)EstiloCelda.Contenido2);
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("") });
                        row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, CellReference = $"L{rowIndex}" });
                        //CombinarCeldas(merge, row, rowIndex, 2, "K", (uint)EstiloCelda.Titulo3);
                        sd.Append(row);
                        contadorSubItem = 0;
                        recursos.Where(r => r.Cod_Agrupador_Tipo_Concepto == x.Cod_Agrupador_Tipo_Concepto).ToList()
                        .ForEach(r =>
                        {
                            contadorSubItem++;
                            rowIndex++;
                            montoTotalAnterior += r.Monto_Facturado_Anterior;
                            montoTotalActual += r.Monto_Facturado_Actual;
                            montoTotal += r.Monto_Facturado_Total;
                            row = new Row { RowIndex = rowIndex };
                            //calculo del factor
                            factorCantidadActul =r.Cod_Tipo_Precio == Constantes.TipoPrecio.MENSUAL ? r.Dias_Facturados_Actual / 30.0 : r.Dias_Facturados_Actual;
                            factorCantidadAnterior = r.Cod_Tipo_Precio == Constantes.TipoPrecio.MENSUAL ? r.Dias_Facturados_Anterior / 30.0 : r.Dias_Facturados_Anterior;
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue($"{contadorItem.ToString().PadLeft(2, '0')}.{contadorSubItem.ToString().PadLeft(2, '0')}") });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"C{rowIndex}", CellValue = new CellValue(r.Concepto) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue(r.Tipo_Precio) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.Number, CellReference = $"E{rowIndex}", CellValue = new CellValue(r.Cantidad_Meses?.ToString()) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"F{rowIndex}", CellValue = new CellValue(Math.Round(r.Precio, 2)) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.Number, CellReference = $"G{rowIndex}", CellValue = new CellValue(Math.Round(factorCantidadAnterior, 2)) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"H{rowIndex}", CellValue = new CellValue(Math.Round(r.Monto_Facturado_Anterior, 2)) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido2, DataType = CellValues.Number, CellReference = $"I{rowIndex}", CellValue = new CellValue(Math.Round(factorCantidadActul, 2)) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda2, DataType = CellValues.Number, CellReference = $"J{rowIndex}", CellValue = new CellValue(Math.Round(r.Monto_Facturado_Actual, 2)) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.Number, CellReference = $"K{rowIndex}", CellValue = new CellValue(Math.Round(factorCantidadActul + factorCantidadAnterior, 2)) });
                            row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"L{rowIndex}", CellValue = new CellValue(Math.Round(r.Monto_Facturado_Total, 2)) });
                            sd.Append(row);
                        });
                    });
                    //totales
                    rowIndex++;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"C{rowIndex}", CellValue = new CellValue("TOTAL") });
                    CombinarCeldas(merge, row, rowIndex, 4, "C", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"H{rowIndex}", CellValue = new CellValue(Math.Round(montoTotalAnterior, 2)) });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda2, DataType = CellValues.Number, CellReference = $"J{rowIndex}", CellValue = new CellValue(Math.Round(montoTotalActual, 2)) });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"L{rowIndex}", CellValue = new CellValue(Math.Round(montoTotal, 2)) });
                    sd.Append(row);
                    //totales de factura
                    rowIndex += 2;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"H{rowIndex}", CellValue = new CellValue("TOTAL BRUTO") });
                    CombinarCeldas(merge, row, rowIndex, 2, "H", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"J{rowIndex}", CellValue = new CellValue(Math.Round(montoTotalActual, 2)) });
                    sd.Append(row);
                    //Igv
                    rowIndex++;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"H{rowIndex}", CellValue = new CellValue("IGV (18%)") });
                    CombinarCeldas(merge, row, rowIndex, 2, "H", (uint)EstiloCelda.Contenido1);
                    double montoIgv = montoTotalActual * 0.18;
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"J{rowIndex}", CellValue = new CellValue(Math.Round(montoIgv, 2)) });
                    sd.Append(row);
                    //Monto Neto
                    rowIndex++;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"H{rowIndex}", CellValue = new CellValue("TOTAL NETO") });
                    CombinarCeldas(merge, row, rowIndex, 2, "H", (uint)EstiloCelda.Titulo3);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Moneda, DataType = CellValues.Number, CellReference = $"J{rowIndex}", CellValue = new CellValue(Math.Round(montoTotalActual + montoIgv, 2)) });
                    sd.Append(row);
                    //Datos legales del documento impreso
                    //emisor
                    rowIndex += 2;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("CONTRATISTA (OCA GLOBAL)") });
                    CombinarCeldas(merge, row, rowIndex, 11, "B", (uint)EstiloCelda.Titulo3);
                    sd.Append(row);
                    //representante oca
                    rowIndex++;
                    row = new Row { RowIndex = rowIndex, Height = 35, CustomHeight = true };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("REPRESENTANTE") });
                    CombinarCeldas(merge, row, rowIndex, 2, "B", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("ALBERTO HUARINGA") });
                    CombinarCeldas(merge, row, rowIndex, 3, "D", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("FIRMA") });
                    CombinarCeldas(merge, row, rowIndex, 2, "G", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"I{rowIndex}", CellValue = new CellValue("") });
                    CombinarCeldas(merge, row, rowIndex, 2, "I", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("FECHA") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"L{rowIndex}", CellValue = new CellValue("") });
                    sd.Append(row);
                    //Cliente
                    rowIndex++;
                    row = new Row { RowIndex = rowIndex };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Titulo3, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue(cliente.Razon_Social) });
                    CombinarCeldas(merge, row, rowIndex, 11, "B", (uint)EstiloCelda.Titulo3);
                    sd.Append(row);
                    //representante oca
                    rowIndex++;
                    row = new Row { RowIndex = rowIndex, Height = 35, CustomHeight = true };
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"B{rowIndex}", CellValue = new CellValue("REPRESENTANTE 1") });
                    CombinarCeldas(merge, row, rowIndex, 2, "B", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"D{rowIndex}", CellValue = new CellValue("") });
                    CombinarCeldas(merge, row, rowIndex, 3, "D", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"G{rowIndex}", CellValue = new CellValue("FIRMA") });
                    CombinarCeldas(merge, row, rowIndex, 2, "G", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"I{rowIndex}", CellValue = new CellValue("") });
                    CombinarCeldas(merge, row, rowIndex, 2, "I", (uint)EstiloCelda.Contenido1);
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"K{rowIndex}", CellValue = new CellValue("FECHA") });
                    row.Append(new Cell { StyleIndex = (uint)EstiloCelda.Contenido1, DataType = CellValues.String, CellReference = $"L{rowIndex}", CellValue = new CellValue("") });
                    sd.Append(row);
                    //guardamos el archivo
                    ws.Append(sd);
                    wsp.Worksheet = ws;
                    wsp.Worksheet.InsertAfter(merge, wsp.Worksheet.Elements<SheetData>().First());
                    //wsp.Worksheet.Save();
                    Sheets sheets = new();
                    Sheet sheet = new()
                    {
                        Name = $"EDP",
                        SheetId = 1,
                        Id = wbp.GetIdOfPart(wsp)
                    };
                    sheets.Append(sheet);
                    wb.Append(sheets);
                    xlsx.WorkbookPart.Workbook = wb;
                    //Estilo del documento
                    AddStyleSheet(xlsx);
                    //Imagen
                    using (var imageStream = new FileStream(Path.Combine(Directory.GetCurrentDirectory(), "img", "logo-excel-oca.jpg"), FileMode.Open))
                    {
                        AddImage(wsp, imageStream, "OCA Global", 2, 1);
                    }
                    xlsx.WorkbookPart.Workbook.Save();
                    xlsx.Close();
                    response.Respuesta = archivo;
                    response.Header = HeaderOk();
                }
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
        #region "Metodos Privados"
        private void AddStyleSheet(SpreadsheetDocument spreadsheet)
        {
            WorkbookStylesPart stylesheet = spreadsheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();
            Stylesheet workbookstylesheet = new();
            Fonts fonts = new(
                new Font(new FontSize() { Val = 10 }, new FontName() { Val = "Calibri" }),// Index 0
                new Font(new FontSize() { Val = 20 }, new Bold()),
                new Font(new FontSize() { Val = 10 }, new Bold(), new FontName() { Val = "Calibri" })
            );
            // <Fills>
            Fills fills = new(
                new Fill(new PatternFill() { PatternType = PatternValues.None }),
                new Fill(new PatternFill() { PatternType = PatternValues.Gray125 }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = "D9D9D9" }) { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = "FFFF99" }) { PatternType = PatternValues.Solid }),
                new Fill(new PatternFill(new ForegroundColor { Rgb = "00B0F0" }) { PatternType = PatternValues.Solid }), //facturable
                new Fill(new PatternFill(new ForegroundColor { Rgb = "FF0000" }) { PatternType = PatternValues.Solid }), //no facturable
                new Fill(new PatternFill(new ForegroundColor { Rgb = "00B050" }) { PatternType = PatternValues.Solid }) //no facturable
            );
            // <Borders>
            Borders borders = new(
                new Border(),
                new Border(
                    new LeftBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin },
                    new DiagonalBorder(new Color() { Auto = true }) { Style = BorderStyleValues.Thin })
            );
            //Formatos
            NumberingFormats numberingFormats = new() { Count = 1};
            numberingFormats.Append(new NumberingFormat() { FormatCode = "_-\"S/\"* #,##0.00_-;-\"S/\"* #,##0.00_-;_-\"S/\"* \" - \"??_-;_-@_-", NumberFormatId = 164 });
            // <CellFormats>
            CellFormats cellFormats = new(
                new CellFormat(),
                new CellFormat { FontId = 1, FillId = 2, BorderId = 1, ApplyFill = true, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center } },
                new CellFormat { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },
                new CellFormat { FontId = 2, FillId = 2, BorderId = 1, ApplyFill = true, ApplyBorder = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },
                new CellFormat { FontId = 2, FillId = 3, BorderId = 1, ApplyFill = true, ApplyBorder = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },
                new CellFormat { NumberFormatId = 164, FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true, ApplyNumberFormat = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },
                new CellFormat { FontId = 0, FillId = 4, BorderId = 1, ApplyBorder = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },//facturable
                new CellFormat { FontId = 0, FillId = 5, BorderId = 1, ApplyBorder = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },// no facturable
                new CellFormat { FontId = 0, FillId = 6, BorderId = 1, ApplyBorder = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } },//valorizado
                new CellFormat { NumberFormatId = 164, FontId = 2, FillId = 3, BorderId = 1, ApplyFill = true, ApplyBorder = true, ApplyNumberFormat = true, Alignment = new Alignment() { Vertical = VerticalAlignmentValues.Center } }
            );
            workbookstylesheet.Append(numberingFormats);
            workbookstylesheet.Append(fonts);
            workbookstylesheet.Append(fills);
            workbookstylesheet.Append(borders);
            workbookstylesheet.Append(cellFormats);
            stylesheet.Stylesheet = workbookstylesheet;
            //stylesheet.Stylesheet.Save();
        }
        private string ObtenerSimboloMoneda(string codigo)
        {
            return codigo == "PEN" ? "S/" : "$";
        }
        private void CombinarCeldas(MergeCells merge, Row row, uint rowIndex, int candidadCeldas, string celdaInicio, uint estilo)
        {
            string auxiliarCelda = "", celdaActual = celdaInicio;
            if (celdaActual.Length == 2)
            {
                auxiliarCelda = celdaActual.Substring(0, 1);
                celdaActual = celdaActual.Substring(1, 1);
            }
            for (int i = 0; i < candidadCeldas - 1; i++)
            {
                int idx = Celdas.IndexOf(celdaActual);
                if (idx + 1 == Celdas.Length)
                {
                    celdaActual = Celdas.Substring(0, 1);
                    auxiliarCelda = Celdas.Substring(auxiliarCelda == "" ? 0 : Celdas.IndexOf(auxiliarCelda) + 1, 1);
                }
                else
                {
                    celdaActual = Celdas.Substring(idx + 1, 1);
                }
                row.Append(new Cell { StyleIndex = estilo, CellReference = $"{auxiliarCelda}{celdaActual}{rowIndex}" });
            }
            merge.Append(new MergeCell() { Reference = new StringValue($"{celdaInicio}{rowIndex}:{auxiliarCelda}{celdaActual}{rowIndex}") });
        }
        private void AddImage(WorksheetPart worksheetPart,
                                    Stream imageStream, string imgDesc,
                                    int colNumber, int rowNumber)
        {
            // We need the image stream more than once, thus we create a memory copy
            MemoryStream imageMemStream = new MemoryStream();
            imageStream.Position = 0;
            imageStream.CopyTo(imageMemStream);
            imageStream.Position = 0;

            var drawingsPart = worksheetPart.DrawingsPart;
            if (drawingsPart == null)
                drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();

            if (!worksheetPart.Worksheet.ChildElements.OfType<Drawing>().Any())
            {
                worksheetPart.Worksheet.Append(new Drawing { Id = worksheetPart.GetIdOfPart(drawingsPart) });
            }

            if (drawingsPart.WorksheetDrawing == null)
            {
                drawingsPart.WorksheetDrawing = new Xdr.WorksheetDrawing();
            }

            var worksheetDrawing = drawingsPart.WorksheetDrawing;

            var bm = new System.Drawing.Bitmap(imageMemStream);
            var imagePart = drawingsPart.AddImagePart(GetImagePartTypeByBitmap(bm));
            imagePart.FeedData(imageStream);

            A.Extents extents = new A.Extents();
            var extentsCx = bm.Width * (long)(914400 / bm.HorizontalResolution);
            var extentsCy = bm.Height * (long)(914400 / bm.VerticalResolution);
            bm.Dispose();

            var colOffset = 0;
            var rowOffset = 0;

            var nvps = worksheetDrawing.Descendants<Xdr.NonVisualDrawingProperties>();
            var nvpId = nvps.Count() > 0
                ? (UInt32Value)worksheetDrawing.Descendants<Xdr.NonVisualDrawingProperties>().Max(p => p.Id.Value) + 1
                : 1U;

            var oneCellAnchor = new Xdr.OneCellAnchor(
                new Xdr.FromMarker
                {
                    ColumnId = new Xdr.ColumnId((colNumber - 1).ToString()),
                    RowId = new Xdr.RowId((rowNumber - 1).ToString()),
                    ColumnOffset = new Xdr.ColumnOffset(colOffset.ToString()),
                    RowOffset = new Xdr.RowOffset(rowOffset.ToString())
                },
                new Xdr.Extent { Cx = extentsCx, Cy = extentsCy },
                new Xdr.Picture(
                    new Xdr.NonVisualPictureProperties(
                        new Xdr.NonVisualDrawingProperties { Id = nvpId, Name = "Picture " + nvpId, Description = imgDesc },
                        new Xdr.NonVisualPictureDrawingProperties(new A.PictureLocks { NoChangeAspect = true })
                    ),
                    new Xdr.BlipFill(
                        new A.Blip { Embed = drawingsPart.GetIdOfPart(imagePart), CompressionState = A.BlipCompressionValues.Print },
                        new A.Stretch(new A.FillRectangle())
                    ),
                    new Xdr.ShapeProperties(
                        new A.Transform2D(
                            new A.Offset { X = 0, Y = 0 },
                            new A.Extents { Cx = extentsCx, Cy = extentsCy }
                        ),
                        new A.PresetGeometry { Preset = A.ShapeTypeValues.Rectangle }
                    )
                ),
                new Xdr.ClientData()
            );

            worksheetDrawing.Append(oneCellAnchor);
        }
        private ImagePartType GetImagePartTypeByBitmap(System.Drawing.Bitmap image)
        {
            if (ImageFormat.Bmp.Equals(image.RawFormat))
                return ImagePartType.Bmp;
            else if (ImageFormat.Gif.Equals(image.RawFormat))
                return ImagePartType.Gif;
            else if (ImageFormat.Png.Equals(image.RawFormat))
                return ImagePartType.Png;
            else if (ImageFormat.Tiff.Equals(image.RawFormat))
                return ImagePartType.Tiff;
            else if (ImageFormat.Icon.Equals(image.RawFormat))
                return ImagePartType.Icon;
            else if (ImageFormat.Jpeg.Equals(image.RawFormat))
                return ImagePartType.Jpeg;
            else if (ImageFormat.Emf.Equals(image.RawFormat))
                return ImagePartType.Emf;
            else if (ImageFormat.Wmf.Equals(image.RawFormat))
                return ImagePartType.Wmf;
            else
                throw new Exception("Image type could not be determined.");
        }
        #endregion
    }
}
