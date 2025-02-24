using ClosedXML.Excel;
using DigitalPIR.Server.DTOs.ReporterDTOs;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using LinqKit;
using System.Linq.Expressions;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Linq;
using System.Collections.Generic;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReporterController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public ReporterController(DatabaseContext context)
        {
            this._context = context;
        }

        [HttpGet("GetGeneralPIRs")]
        public async Task<List<GeneralPIRsDto>> GetGeneralPIRs()
        {
            List<PIR> pirs = await _context.PIR.Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Company).ThenInclude(p => p.Flags).Where(p => p.IsActive == true).ToListAsync();
            List<GeneralPIRsDto> reportData = new List<GeneralPIRsDto>();

            foreach(var item in pirs)
            {
                int timeStatus = await GetTimingStatusReport(item);
                reportData.Add(new GeneralPIRsDto
                {
                    PIRID = item.PIRID,
                    ControlNumber = item.ControlNumber,
                    Status = item.FollowUpStatus,
                    TimeStatus = timeStatus,
                    Defect = item.Category?.Code ?? "None" 
                });
            }

            return reportData;
        }

        [HttpGet("GetUserPIRs/{UserID}")]
        public async Task<List<GeneralPIRsDto>> GetUserPIRs(int UserID)
        {
            List<PIR> pirs = await _context.PIR.Include(p => p.Staff).Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Company).ThenInclude(p => p.Flags).Where(p => p.IsActive == true && p.Staff.UserID == UserID).ToListAsync();
            List<GeneralPIRsDto> reportData = new List<GeneralPIRsDto>();

            foreach (var item in pirs)
            {
                int timeStatus = await GetTimingStatusReport(item);
                reportData.Add(new GeneralPIRsDto
                {
                    PIRID = item.PIRID,
                    ControlNumber = item.ControlNumber,
                    Status = item.FollowUpStatus,
                    TimeStatus = timeStatus,
                    Defect = item.Category?.Code ?? "None"
                });
            }

            return reportData;
        }

        [HttpGet("GetCompanyPIRs/{CompanyID}")]
        public async Task<List<GeneralPIRsDto>> GetCompanyPIRs(int CompanyID)
        {
            List<PIR> pirs = await _context.PIR.Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Company).ThenInclude(p => p.Flags).Where(p => p.IsActive == true && p.Company.CompanyID == CompanyID).ToListAsync();
            List<GeneralPIRsDto> reportData = new List<GeneralPIRsDto>();

            foreach (var item in pirs)
            {
                int timeStatus = await GetTimingStatusReport(item);
                reportData.Add(new GeneralPIRsDto
                {
                    PIRID = item.PIRID,
                    ControlNumber = item.ControlNumber,
                    Status = item.FollowUpStatus,
                    TimeStatus = timeStatus,
                    Defect = item.Category?.Code ?? "None"
                });
            }

            return reportData;
        }
        
        [HttpGet("GetSupplierPIRs/{SupplierID}")]
        public async Task<List<GeneralPIRsDto>> GetSupplierPIRs(int SupplierID)
        {
            List<PIR> pirs = await _context.PIR.Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Company).ThenInclude(p => p.Flags).Where(p => p.IsActive == true && p.Supplier.SupplierID == SupplierID).ToListAsync();
            List<GeneralPIRsDto> reportData = new List<GeneralPIRsDto>();

            foreach (var item in pirs)
            {
                int timeStatus = await GetTimingStatusReport(item);
                reportData.Add(new GeneralPIRsDto
                {
                    PIRID = item.PIRID,
                    ControlNumber = item.ControlNumber,
                    Status = item.FollowUpStatus,
                    TimeStatus = timeStatus,
                    Defect = item.Category?.Code ?? "None"
                });
            }

            return reportData;
        }

        [HttpGet("GetModelPIRs/{ModelID}")]
        public async Task<List<GeneralPIRsDto>> GetModelPIRs(int ModelID)
        {
            List<PIR> pirs = await _context.PIR.Include(p => p.Model).Include(p => p.Category).Include(p => p.Supplier).Include(p => p.Company).ThenInclude(p => p.Flags).Where(p => p.IsActive == true && p.Model.ModelID == ModelID).ToListAsync();
            List<GeneralPIRsDto> reportData = new List<GeneralPIRsDto>();

            foreach (var item in pirs)
            {
                int timeStatus = await GetTimingStatusReport(item);
                reportData.Add(new GeneralPIRsDto
                {
                    PIRID = item.PIRID,
                    ControlNumber = item.ControlNumber,
                    Status = item.FollowUpStatus,
                    TimeStatus = timeStatus,
                    Defect = item.Category?.Code ?? "None"
                });
            }

            return reportData;
        }

        [HttpGet("GetAllPIRs")]
        public async Task<List<PIR>> GetAllPIRs()
        {
            List<PIR> pirs = await _context.PIR.Include(u => u.MadeBy).Include(u => u.Staff).Include(p => p.Parts).ThenInclude(p => p.PartInfo)
                .Include(p => p.Category).Include(p => p.Supplier).Include(t => t.TotalTally).Include(f => f.FollowUpLogs)
                .Include(p => p.Plan).ThenInclude(p => p.InitialFile).Include(p => p.Plan).ThenInclude(p => p.FinalFile)
                .Include(q => q.Q3).Include(c => c.Company).ThenInclude(c => c.Flags)
                .Where(p => p.IsActive == true && p.Status != 3).ToListAsync();

            return pirs;
        }

        [HttpGet("GetTimingStatusReport")]
        private async Task<int> GetTimingStatusReport(PIR pir)
        {
            AlertTimeLimit times = new AlertTimeLimit();
            int timingStatus = 0;

            switch (pir.FollowUpStatus)
            {
                case 0: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1); break;
                case 1: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 2: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == pir.Company.Flags.AlertID); break;
                case 3:
                    if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                        times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 3);
                    else
                        times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 4);
                    break;
                case 4:
                    switch (pir.ScrapAt)
                    {
                        case 3: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 16); break;
                        case 4: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 17); break;
                        case 5: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 18); break;
                        case 6: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 19); break;
                        case 7: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 20); break;
                        case 8: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 21); break;
                        case 9: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 22); break;
                    }
                    break;
                case 5:
                    times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 23); break;
                case 7: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 8: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 1); break;
                case 10: times = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 24); break;
            }

            if ((DateTime.Now - pir.LastMoveDate).TotalHours <= times.OnTime)
            {
                timingStatus = 1;
            }
            else if ((DateTime.Now - pir.LastMoveDate).TotalHours > times.OnTime && (DateTime.Now - pir.LastMoveDate).TotalHours <= times.Overdue)
            {
                timingStatus = 2;
            }
            else
            {
                timingStatus = 3;
            }

            return timingStatus;
        }

        [HttpPost("GetExcelReportTest")]
        public async Task<IActionResult> GetExcelReportTest([FromBody] List<int> PIRIDs)
        {
            try
            {
                List<PIR> PIRs = _context.PIR.Include(u => u.MadeBy).Include(u => u.Staff).Include(p => p.Parts).ThenInclude(p => p.PartInfo)
                                .Include(p => p.Category).Include(p => p.Supplier).Include(t => t.TotalTally).Include(f => f.FollowUpLogs)
                                .Include(p => p.Plan).ThenInclude(p => p.InitialFile).Include(p => p.Plan).ThenInclude(p => p.FinalFile)
                                .Include(q => q.Q3).Include(c => c.Company).ThenInclude(c => c.Flags)
                                .Where(pir => PIRIDs.Contains(pir.PIRID)).ToList();
                var templateUri = await _context.ResourceUris.Where(r => r.Name.Contains("Bitacora") && r.type.Contains("xlsx")).FirstOrDefaultAsync();
                string templatePath = templateUri.Uri;
                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet("PIR List");
                    var table = worksheet.Table("Table1");

                    var templateRowStyle = table.Row(5).Style;
                    int currentRow = table.LastRowUsed().RowNumber();
                    foreach (var pir in PIRs)
                    {
                        if (currentRow == 5)
                        {
                            // Insertar una nueva fila directamente después de la última fila estilizada
                            worksheet.Row(currentRow).Style = templateRowStyle;

                            worksheet.Cell(currentRow, 1).Value = pir.ControlNumber;
                            worksheet.Cell(currentRow, 2).Value = pir.Date.ToString("dd/MM/yyyy");
                            worksheet.Cell(currentRow, 3).Value = pir.MadeBy.DisplayName;
                            worksheet.Cell(currentRow, 4).Value = pir.Area;
                            worksheet.Cell(currentRow, 5).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartNumber;
                            worksheet.Cell(currentRow, 6).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartDescription;
                            worksheet.Cell(currentRow, 7).Value = pir.Category.Code;
                            worksheet.Cell(currentRow, 8).Value = pir.Supplier.SupplierName;
                            worksheet.Cell(currentRow, 9).Value = pir.TotalTally.Inspected;
                            worksheet.Cell(currentRow, 10).Value = pir.TotalTally.Reworked_Scraped;
                            worksheet.Cell(currentRow, 11).Value = pir.TotalTally.Rejected;
                            worksheet.Cell(currentRow, 12).Value = pir.Staff.DisplayName;
                            if (pir.Q3 != null && pir.Q3.Count > 0)
                                worksheet.Cell(currentRow, 13).Value = FormatDate(pir.Q3.FirstOrDefault().UploadDate);
                            else
                                worksheet.Cell(currentRow, 13).Value = "No 4D";
                            if (pir.Plan != null)
                            {
                                if (pir.Plan.FinalFile != null)
                                    worksheet.Cell(currentRow, 14).Value = FormatDate(pir.Plan.FinalFile.UploadDate);
                                else if (pir.Plan.InitialFile != null)
                                    worksheet.Cell(currentRow, 14).Value = FormatDate(pir.Plan.InitialFile.UploadDate);
                                else
                                    worksheet.Cell(currentRow, 14).Value = "No 8D";
                            }
                            else
                                worksheet.Cell(currentRow, 14).Value = "No 8D";

                            //Revision COMPAS
                            worksheet.Cell(currentRow, 15).Value = GetStatusDate(true, 7, pir);
                            worksheet.Cell(currentRow, 16).Value = GetStatusDate(false, 7, pir);
                            worksheet.Cell(currentRow, 17).Value = await GetStatusTime(7, pir);
                            worksheet.Cell(currentRow, 18).Value = await GetTimeOut(7, pir);
                            //Revision Supplier
                            worksheet.Cell(currentRow, 19).Value = GetStatusDate(true, 3, pir);
                            worksheet.Cell(currentRow, 20).Value = GetStatusDate(false, 3, pir);
                            worksheet.Cell(currentRow, 21).Value = await GetStatusTime(3, pir);
                            worksheet.Cell(currentRow, 22).Value = await GetTimeOut(3, pir);
                            //Creation of Documentation
                            worksheet.Cell(currentRow, 23).Value = GetStatusDate(true, 2, pir);
                            worksheet.Cell(currentRow, 24).Value = GetStatusDate(false, 2, pir);
                            worksheet.Cell(currentRow, 25).Value = await GetStatusTime(2, pir);
                            worksheet.Cell(currentRow, 26).Value = await GetTimeOut(2, pir);
                            //Documentation Review
                            worksheet.Cell(currentRow, 27).Value = GetStatusDate(true, 10, pir);
                            worksheet.Cell(currentRow, 28).Value = GetStatusDate(false, 10, pir);
                            worksheet.Cell(currentRow, 29).Value = await GetStatusTime(10, pir);
                            worksheet.Cell(currentRow, 30).Value = await GetTimeOut(10, pir);
                            //Ready to Send Parts
                            worksheet.Cell(currentRow, 31).Value = GetStatusDate(true, 5, pir);
                            worksheet.Cell(currentRow, 32).Value = GetStatusDate(false, 5, pir);
                            worksheet.Cell(currentRow, 33).Value = await GetStatusTime(5, pir);
                            worksheet.Cell(currentRow, 34).Value = await GetTimeOut(5, pir);
                            //Parts Sent
                            worksheet.Cell(currentRow, 35).Value = GetStatusDate(true, 5, pir);
                            worksheet.Cell(currentRow, 36).Value = GetStatusDate(false, 5, pir);
                            worksheet.Cell(currentRow, 37).Value = await GetStatusTime(5, pir);
                            worksheet.Cell(currentRow, 38).Value = await GetTimeOut(5, pir);
                            //Ready to Close
                            worksheet.Cell(currentRow, 39).Value = GetStatusDate(true, 6, pir);
                            worksheet.Cell(currentRow, 40).Value = GetStatusDate(false, 6, pir);
                            worksheet.Cell(currentRow, 41).Value = await GetStatusTime(6, pir);
                            worksheet.Cell(currentRow, 42).Value = await GetTimeOut(6, pir);
                            //Closed
                            worksheet.Cell(currentRow, 43).Value = GetStatusDate(true, 11, pir);
                        }
                        else
                        {
                            var newRow = table.DataRange.InsertRowsBelow(1).First();
                            newRow.Style = templateRowStyle;

                            newRow.Cell(1).Value = pir.ControlNumber;
                            newRow.Cell(2).Value = pir.Date.ToString("dd/MM/yyyy");
                            newRow.Cell(3).Value = pir.MadeBy.DisplayName;
                            newRow.Cell(4).Value = pir.Area;
                            newRow.Cell(5).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartNumber;
                            newRow.Cell(6).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartDescription;
                            newRow.Cell(7).Value = pir.Category.Code;
                            newRow.Cell(8).Value = pir.Supplier.SupplierName;
                            newRow.Cell(9).Value = pir.TotalTally.Inspected;
                            newRow.Cell(10).Value = pir.TotalTally.Reworked_Scraped;
                            newRow.Cell(11).Value = pir.TotalTally.Rejected;
                            newRow.Cell(12).Value = pir.Staff.DisplayName;
                            if (pir.Q3 != null && pir.Q3.Count > 0)
                                newRow.Cell(13).Value = FormatDate(pir.Q3.FirstOrDefault().UploadDate);
                            else
                                newRow.Cell(13).Value = "No 4D";
                            if (pir.Plan != null && pir.Plan.InitialFile != null)
                                newRow.Cell(14).Value = FormatDate(pir.Plan.InitialFile.UploadDate);
                            else
                                newRow.Cell(14).Value = "No 8D";
                            //Revision COMPAS
                            newRow.Cell(15).Value = GetStatusDate(true, 7, pir);
                            newRow.Cell(16).Value = GetStatusDate(false, 7, pir);
                            newRow.Cell(17).Value = await GetStatusTime(7, pir);
                            newRow.Cell(18).Value = await GetTimeOut(7, pir);
                            //Revision Supplier
                            newRow.Cell(19).Value = GetStatusDate(true, 3, pir);
                            newRow.Cell(20).Value = GetStatusDate(false, 3, pir);
                            newRow.Cell(21).Value = await GetStatusTime(3, pir);
                            newRow.Cell(22).Value = await GetTimeOut(3, pir);
                            //Creation of Documentation
                            newRow.Cell(23).Value = GetStatusDate(true, 2, pir);
                            newRow.Cell(24).Value = GetStatusDate(false, 2, pir);
                            newRow.Cell(25).Value = await GetStatusTime(2, pir);
                            newRow.Cell(26).Value = await GetTimeOut(2, pir);
                            //Documentation Review
                            newRow.Cell(27).Value = GetStatusDate(true, 10, pir);
                            newRow.Cell(28).Value = GetStatusDate(false, 10, pir);
                            newRow.Cell(29).Value = await GetStatusTime(10, pir);
                            newRow.Cell(30).Value = await GetTimeOut(10, pir);
                            //Ready to Send Parts
                            newRow.Cell(31).Value = GetStatusDate(true, 5, pir);
                            newRow.Cell(32).Value = GetStatusDate(false, 5, pir);
                            newRow.Cell(33).Value = await GetStatusTime(5, pir);
                            newRow.Cell(34).Value = await GetTimeOut(5, pir);
                            //Parts Sent
                            newRow.Cell(35).Value = GetStatusDate(true, 5, pir);
                            newRow.Cell(36).Value = GetStatusDate(false, 5, pir);
                            newRow.Cell(37).Value = await GetStatusTime(5, pir);
                            newRow.Cell(38).Value = await GetTimeOut(5, pir);
                            //Ready to Close
                            newRow.Cell(39).Value = GetStatusDate(true, 6, pir);
                            newRow.Cell(40).Value = GetStatusDate(false, 6, pir);
                            newRow.Cell(41).Value = await GetStatusTime(6, pir);
                            newRow.Cell(42).Value = await GetTimeOut(6, pir);
                            //Closed
                            newRow.Cell(43).Value = GetStatusDate(true, 11, pir);
                        }

                        for (int col = 1; col <= 43; col++)
                        {
                            var cell = worksheet.Cell(currentRow, col);
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            cell.Style.Font.FontSize = 12;
                        }
                        worksheet.Row(currentRow).Height = 30;

                        currentRow++;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        stream.Seek(0, SeekOrigin.Begin);

                        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Usage Details Log.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Error in excel: " + ex.Message);
            }
        }

        //Request Test:
        //"{\"PIRID\":null,\"CreationDate\":null,\"MadeByID\":null,\"Area\":\"\",\"PartNumber\":\"\",\"PartName\":\"\",\"DefectCategoryID\":null,\"SupplierID\":null,\"Inspected\":null,\"Reworked\":null,\"Rejected\":null,\"StaffID\":null,\"SentDate\":null,\"PIRSignedDate\":null,\"Judgement\":\"\",\"Date4D\":null,\"Status4D\":\"\",\"Date8D\":null,\"Status8D\":\"\",\"Sent\":\"\",\"Q3Days\":null,\"Q4Days\":null,\"PIRSignedDays\":null,\"Comments\":\"\"}"

        [HttpPost("GetExcelReport")]
        public async Task<IActionResult> GetExcelReport([FromBody] string jsonData)
        {
            {
                List<PIR> PIRs = new List<PIR>();
                ExcelReporterDto filters = new ExcelReporterDto();

                try
                {
                    // Deserializar el JSON en el objeto ExcelReporterDto
                    filters = JsonConvert.DeserializeObject<ExcelReporterDto>(jsonData, new JsonSerializerSettings
                    {
                        ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
                        NullValueHandling = NullValueHandling.Ignore
                    });

                    // Verifica si se deserializó correctamente
                    if (filters == null)
                    {
                        return BadRequest("Error al deserializar el JSON.");
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest($"Error al procesar el JSON: {ex.Message}");
                }

                try
                {
                    var query = _context.PIR.Include(u => u.MadeBy)
                        .Include(u => u.Staff)
                        .Include(p => p.Parts).ThenInclude(p => p.PartInfo)
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Include(t => t.TotalTally)
                        .Include(f => f.FollowUpLogs)
                        .Include(p => p.Plan).ThenInclude(p => p.InitialFile)
                        .Include(q => q.Q3)
                        .Include(c => c.Company).ThenInclude(c => c.Flags)
                        .Where(p => p.IsActive == true && p.Status != 3)
                        .AsQueryable();

                    if (filters.PIR.Any())
                    {
                        query = query.Where(p => filters.PIR.Contains(p.ControlNumber));
                    }
                    if (filters.ElaborationDate.Any())
                    {
                        query = query.Where(p => filters.ElaborationDate.Contains(p.Date.Date.ToString("dd/MM/yyyy")));
                    }
                    if (filters.MadeBy.Any())
                    {
                        query = query.Where(p => filters.MadeBy.Contains(p.MadeBy.DisplayName));
                    }
                    if (filters.Area.Any())
                    {
                        query = query.Where(p => filters.Area.Contains(p.Area));
                    }
                    if (filters.PartNumber.Any())
                    {
                        query = query.Where(p => p.Parts.Any(part => filters.PartNumber.Contains(part.PartInfo.PartNumber)));
                    }
                    if (filters.PartName.Any())
                    {
                        query = query.Where(p => p.Parts.Any(part => filters.PartName.Contains(part.PartInfo.PartDescription)));
                    }
                    if (filters.Defect.Any())
                    {
                        query = query.Where(p => filters.Defect.Contains(p.Category.Description));
                    }
                    if (filters.Supplier.Any())
                    {
                        query = query.Where(p => filters.Supplier.Contains(p.Supplier.SupplierName));
                    }
                    if (filters.Inspected.Any())
                    {
                        query = query.Where(p => filters.Inspected.Contains(p.TotalTally.Inspected.ToString()));
                    }
                    if (filters.Reworked.Any())
                    {
                        query = query.Where(p => filters.Reworked.Contains(p.TotalTally.Reworked_Scraped.ToString()));
                    }
                    if (filters.NG.Any())
                    {
                        query = query.Where(p => filters.NG.Contains(p.TotalTally.Rejected.ToString()));
                    }
                    if (filters.Staff.Any())
                    {
                        query = query.Where(p => filters.Staff.Contains(p.Staff.DisplayName));
                    }
                    if (filters.Date4D.Any())
                    {
                        query = query.Where(p => p.Q3 != null && p.Q3.Count > 0 && filters.Date4D.Contains(FormatDate(p.Q3.FirstOrDefault().UploadDate)));
                    }
                    if (filters.Date8D.Any())
                    {
                        query = query.Where(p => p.Plan != null && p.Plan.InitialFile != null && filters.Date8D.Contains(FormatDate(p.Plan.InitialFile.UploadDate)));
                    }

                    //Revision COMPAS
                    if (filters.StartDateRevision.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDateRevision.Contains(GetStatusDate(true, 7, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDateRevision.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDateRevision.Contains(GetStatusDate(true, 7, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpRevision.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StageTimpRevision.Contains(await GetStatusTime(7, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutRevision.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutRevision.Contains(await GetTimeOut(7, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Revision Supplier
                    if (filters.StartDateSupplier.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDateSupplier.Contains(GetStatusDate(true, 3, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDateSupplier.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDateSupplier.Contains(GetStatusDate(true, 3, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpSupplier.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StageTimpSupplier.Contains(await GetStatusTime(3, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutSupplier.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutSupplier.Contains(await GetTimeOut(3, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Creation of Documentation
                    if (filters.StartDateDocumentation.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDateDocumentation.Contains(GetStatusDate(true, 2, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDateDocumentation.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDateDocumentation.Contains(GetStatusDate(true, 2, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpDocumentation.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StageTimpDocumentation.Contains(await GetStatusTime(2, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutDocumentation.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutDocumentation.Contains(await GetTimeOut(2, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Documentation Review
                    if (filters.StartDateDocReview.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDateDocReview.Contains(GetStatusDate(true, 10, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDateDocReview.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDateDocReview.Contains(GetStatusDate(true, 10, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpDocReview.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StageTimpDocReview.Contains(await GetStatusTime(10, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutDocReview.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutDocReview.Contains(await GetTimeOut(10, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Ready To Send Parts
                    if (filters.StartDateReadyToSend.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDateReadyToSend.Contains(GetStatusDate(true, 4, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDateReadyToSend.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDateReadyToSend.Contains(GetStatusDate(true, 4, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpReadyToSend.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StageTimpReadyToSend.Contains(await GetStatusTime(4, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutReadyToSend.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutReadyToSend.Contains(await GetTimeOut(4, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Parts Sent
                    if (filters.StartDatePartsSent.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDatePartsSent.Contains(GetStatusDate(true, 5, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDatePartsSent.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDatePartsSent.Contains(GetStatusDate(true, 5, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpPartsSent.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDatePartsSent.Contains(await GetStatusTime(5, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutPartsSent.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutPartsSent.Contains(await GetTimeOut(5, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Ready To Close
                    if (filters.StartDateReadyToClose.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StartDateReadyToClose.Contains(GetStatusDate(true, 6, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.EndDateReadyToClose.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.EndDateReadyToClose.Contains(GetStatusDate(true, 6, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.StageTimpReadyToClose.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.StageTimpReadyToClose.Contains(await GetStatusTime(6, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }
                    if (filters.TimeOutReadyToClose.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.TimeOutReadyToClose.Contains(await GetTimeOut(6, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    //Closed
                    if (filters.ClosedDate.Any())
                    {
                        var queryList = query.ToList();
                        var filteredList = new List<PIR>();

                        foreach (var p in queryList)
                        {
                            if (filters.ClosedDate.Contains(GetStatusDate(true, 11, p)))
                            {
                                filteredList.Add(p);
                            }
                        }

                        query = filteredList.AsQueryable();
                    }

                    query = query.AsQueryable();
                    PIRs = query.ToList();
                }
                catch (Exception ex)
                {
                    return BadRequest("Error in query: " + ex.Message);
                }

                try
                {
                    var templateUri = await _context.ResourceUris.Where(r => r.Name.Contains("Bitacora") && r.type.Contains("xlsx")).FirstOrDefaultAsync();
                    string templatePath = templateUri.Uri;
                    using (var workbook = new XLWorkbook(templatePath))
                    {
                        var worksheet = workbook.Worksheet("PIR List");
                        var table = worksheet.Table("Table1");

                        var templateRowStyle = table.Row(5).Style;
                        int currentRow = table.LastRowUsed().RowNumber();
                        foreach (var pir in PIRs)
                        {
                            if (currentRow == 5)
                            {
                                // Insertar una nueva fila directamente después de la última fila estilizada
                                worksheet.Row(currentRow).Style = templateRowStyle;

                                worksheet.Cell(currentRow, 1).Value = pir.ControlNumber;
                                worksheet.Cell(currentRow, 2).Value = pir.Date.ToString("dd/MM/yyyy");
                                worksheet.Cell(currentRow, 3).Value = pir.MadeBy.DisplayName;
                                worksheet.Cell(currentRow, 4).Value = pir.Area;
                                worksheet.Cell(currentRow, 5).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartNumber;
                                worksheet.Cell(currentRow, 6).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartDescription;
                                worksheet.Cell(currentRow, 7).Value = pir.Category.Code;
                                worksheet.Cell(currentRow, 8).Value = pir.Supplier.SupplierName;
                                worksheet.Cell(currentRow, 9).Value = pir.TotalTally.Inspected;
                                worksheet.Cell(currentRow, 10).Value = pir.TotalTally.Reworked_Scraped;
                                worksheet.Cell(currentRow, 11).Value = pir.TotalTally.Rejected;
                                worksheet.Cell(currentRow, 12).Value = pir.Staff.DisplayName;
                                if(pir.Q3 != null && pir.Q3.Count > 0)
                                    worksheet.Cell(currentRow, 13).Value = FormatDate(pir.Q3.FirstOrDefault().UploadDate);
                                else
                                    worksheet.Cell(currentRow, 13).Value = "No 4D";
                                if (pir.Plan != null && pir.Plan.InitialFile != null)
                                    worksheet.Cell(currentRow, 14).Value = FormatDate(pir.Plan.InitialFile.UploadDate);
                                else
                                    worksheet.Cell(currentRow, 14).Value = "No 8D";
                                
                                //Revision COMPAS
                                worksheet.Cell(currentRow, 15).Value = GetStatusDate(true, 7, pir);
                                worksheet.Cell(currentRow, 16).Value = GetStatusDate(false, 7, pir);
                                worksheet.Cell(currentRow, 17).Value = await GetStatusTime(7, pir);
                                worksheet.Cell(currentRow, 18).Value = await GetTimeOut(7, pir);
                                //Revision Supplier
                                worksheet.Cell(currentRow, 19).Value = GetStatusDate(true, 3, pir);
                                worksheet.Cell(currentRow, 20).Value = GetStatusDate(false, 3, pir);
                                worksheet.Cell(currentRow, 21).Value = await GetStatusTime(3, pir);
                                worksheet.Cell(currentRow, 22).Value = await GetTimeOut(3, pir);
                                //Creation of Documentation
                                worksheet.Cell(currentRow, 23).Value = GetStatusDate(true, 2, pir);
                                worksheet.Cell(currentRow, 24).Value = GetStatusDate(false, 2, pir);
                                worksheet.Cell(currentRow, 25).Value = await GetStatusTime(2, pir);
                                worksheet.Cell(currentRow, 26).Value = await GetTimeOut(2, pir);
                                //Documentation Review
                                worksheet.Cell(currentRow, 27).Value = GetStatusDate(true, 10, pir);
                                worksheet.Cell(currentRow, 28).Value = GetStatusDate(false, 10, pir);
                                worksheet.Cell(currentRow, 29).Value = await GetStatusTime(10, pir);
                                worksheet.Cell(currentRow, 30).Value = await GetTimeOut(10, pir);
                                //Ready to Send Parts
                                worksheet.Cell(currentRow, 31).Value = GetStatusDate(true, 5, pir);
                                worksheet.Cell(currentRow, 32).Value = GetStatusDate(false, 5, pir);
                                worksheet.Cell(currentRow, 33).Value = await GetStatusTime(5, pir);
                                worksheet.Cell(currentRow, 34).Value = await GetTimeOut(5, pir);
                                //Parts Sent
                                worksheet.Cell(currentRow, 35).Value = GetStatusDate(true, 5, pir);
                                worksheet.Cell(currentRow, 36).Value = GetStatusDate(false, 5, pir);
                                worksheet.Cell(currentRow, 37).Value = await GetStatusTime(5, pir);
                                worksheet.Cell(currentRow, 38).Value = await GetTimeOut(5, pir);
                                //Ready to Close
                                worksheet.Cell(currentRow, 39).Value = GetStatusDate(true, 6, pir);
                                worksheet.Cell(currentRow, 40).Value = GetStatusDate(false, 6, pir);
                                worksheet.Cell(currentRow, 41).Value = await GetStatusTime(6, pir);
                                worksheet.Cell(currentRow, 42).Value = await GetTimeOut(6, pir);
                                //Closed
                                worksheet.Cell(currentRow, 43).Value = GetStatusDate(true, 11, pir);
                            }
                            else
                            {
                                var newRow = table.DataRange.InsertRowsBelow(1).First();
                                newRow.Style = templateRowStyle;

                                newRow.Cell(1).Value = pir.ControlNumber;
                                newRow.Cell(2).Value = pir.Date.ToString("dd/MM/yyyy");
                                newRow.Cell(3).Value = pir.MadeBy.DisplayName;
                                newRow.Cell(4).Value = pir.Area;
                                newRow.Cell(5).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartNumber;
                                newRow.Cell(6).Value = pir.Parts.FirstOrDefault()?.PartInfo.PartDescription;
                                newRow.Cell(7).Value = pir.Category.Code;
                                newRow.Cell(8).Value = pir.Supplier.SupplierName;
                                newRow.Cell(9).Value = pir.TotalTally.Inspected;
                                newRow.Cell(10).Value = pir.TotalTally.Reworked_Scraped;
                                newRow.Cell(11).Value = pir.TotalTally.Rejected;
                                newRow.Cell(12).Value = pir.Staff.DisplayName;
                                if (pir.Q3 != null && pir.Q3.Count > 0)
                                    newRow.Cell(13).Value = FormatDate(pir.Q3.FirstOrDefault().UploadDate);
                                else
                                    newRow.Cell(13).Value = "No 4D";
                                if (pir.Plan != null && pir.Plan.InitialFile != null)
                                    newRow.Cell(14).Value = FormatDate(pir.Plan.InitialFile.UploadDate);
                                else
                                    newRow.Cell(14).Value = "No 8D";
                                //Revision COMPAS
                                newRow.Cell(15).Value = GetStatusDate(true, 7, pir);
                                newRow.Cell(16).Value = GetStatusDate(false, 7, pir);
                                newRow.Cell(17).Value = await GetStatusTime(7, pir);
                                newRow.Cell(18).Value = await GetTimeOut(7, pir);
                                //Revision Supplier
                                newRow.Cell(19).Value = GetStatusDate(true, 3, pir);
                                newRow.Cell(20).Value = GetStatusDate(false, 3, pir);
                                newRow.Cell(21).Value = await GetStatusTime(3, pir);
                                newRow.Cell(22).Value = await GetTimeOut(3, pir);
                                //Creation of Documentation
                                newRow.Cell(23).Value = GetStatusDate(true, 2, pir);
                                newRow.Cell(24).Value = GetStatusDate(false, 2, pir);
                                newRow.Cell(25).Value = await GetStatusTime(2, pir);
                                newRow.Cell(26).Value = await GetTimeOut(2, pir);
                                //Documentation Review
                                newRow.Cell(27).Value = GetStatusDate(true, 10, pir);
                                newRow.Cell(28).Value = GetStatusDate(false, 10, pir);
                                newRow.Cell(29).Value = await GetStatusTime(10, pir);
                                newRow.Cell(30).Value = await GetTimeOut(10, pir);
                                //Ready to Send Parts
                                newRow.Cell(31).Value = GetStatusDate(true, 5, pir);
                                newRow.Cell(32).Value = GetStatusDate(false, 5, pir);
                                newRow.Cell(33).Value = await GetStatusTime(5, pir);
                                newRow.Cell(34).Value = await GetTimeOut(5, pir);
                                //Parts Sent
                                newRow.Cell(35).Value = GetStatusDate(true, 5, pir);
                                newRow.Cell(36).Value = GetStatusDate(false, 5, pir);
                                newRow.Cell(37).Value = await GetStatusTime(5, pir);
                                newRow.Cell(38).Value = await GetTimeOut(5, pir);
                                //Ready to Close
                                newRow.Cell(39).Value = GetStatusDate(true, 6, pir);
                                newRow.Cell(40).Value = GetStatusDate(false, 6, pir);
                                newRow.Cell(41).Value = await GetStatusTime(6, pir);
                                newRow.Cell(42).Value = await GetTimeOut(6, pir);
                                //Closed
                                newRow.Cell(43).Value = GetStatusDate(true, 11, pir);
                            }

                            for (int col = 1; col <= 43; col++)
                            {
                                var cell = worksheet.Cell(currentRow, col);
                                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                                cell.Style.Font.FontSize = 12;
                            }
                            worksheet.Row(currentRow).Height = 30;

                            currentRow++;
                        }

                        using (var stream = new MemoryStream())
                        {
                            workbook.SaveAs(stream);
                            stream.Seek(0, SeekOrigin.Begin);

                            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Usage Details Log.xlsx");
                        }
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest("Error in excel: " + ex.Message);
                }
            }
        }

        [HttpGet("FormatDate")]
        public string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd/MM/yyyy") : "Date not setted";
        }

        [HttpGet("GetStatusDate")]
        private string GetStatusDate(bool isStart, int status, PIR pir)
        {
            DateTime? date = null;
            if (pir.FollowUpLogs != null)
            {
                if (pir.FollowUpLogs.Any(s => s.FollowUpStatus == status))
                {
                    var FollowUp = pir.FollowUpLogs.LastOrDefault(s => s.FollowUpStatus == status);
                    date = isStart ? FollowUp.InitialDate : FollowUp.EndDate;
                }
            }

            return FormatDate(date);
        }

        [HttpGet("GetStatusTime")]
        private async Task<string> GetStatusTime(int status, PIR pir)
        {
            int? time = null;
            ActionResult<int> actionResult = await TimeStatus(status, pir); ;
            time = actionResult.Value;

            if (time == null)
                return "Error";
            else if (time == 0)
                return "N/A";
            else
                return time.ToString() + " Hrs";
        }

        [HttpGet("TimeStatus")]
        private async Task<int?> TimeStatus(int status, PIR pir)
        {
            AlertTimeLimit time = new AlertTimeLimit();
            int? takedTime = 0;
            switch (status)
            {
                case 2: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == pir.Company.Flags.AlertID); break;
                case 3:
                    if (pir.Supplier.CountryCode.IndexOf("Mex") > -1)
                        time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 3);
                    else
                        time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 4);
                    break;
                case 4:
                    switch (pir.ScrapAt)
                    {
                        case 3: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 16); break;
                        case 4: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 17); break;
                        case 5: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 18); break;
                        case 6: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 19); break;
                        case 7: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 20); break;
                        case 8: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 21); break;
                        case 9: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 22); break;
                    }
                    break;
                case 5: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 23); break;
                case 6: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 23); break;
                case 7: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 2); break;
                case 10: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 24); break;
            }

            if (time == null)
                return -1;

            return time.OnTime;
        }

        [HttpGet("GetTimeOut")]
        private async Task<string> GetTimeOut(int status, PIR pir)
        {
            int? time = null;
            ActionResult<int> actionResult = await TimeStatus(status, pir);
            time = actionResult.Value; 

            if (time == null)
                return "";
            else if (time == 0)
                return "N/A";

            int duration = 0;
            string result = string.Empty;
            try
            {
                if (pir.FollowUpLogs == null)
                    return "Not Registered";

                var FollowUp = pir.FollowUpLogs.LastOrDefault(s => s.FollowUpStatus == status);
                if (FollowUp == null)
                    return "Not Registered";

                if (pir.FollowUpStatus == status)
                {
                    duration = (int)(DateTime.Now - FollowUp.InitialDate).TotalHours;
                    duration = duration - (int)time;

                    int actualDays = duration / 24;

                    if (actualDays < 0)
                        return "N/A";

                    result = $"{actualDays} Days";

                    return result;
                }

                duration = (int)(FollowUp.EndDate.Value - FollowUp.InitialDate).TotalHours;
                if (time == null)
                    return "Error";

                duration = duration - (int)time;

                int days = duration / 24;

                if (days < 0)
                    return "N/A";

                result = $"{days} Days";

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return result;
            }
        }
    }
}
