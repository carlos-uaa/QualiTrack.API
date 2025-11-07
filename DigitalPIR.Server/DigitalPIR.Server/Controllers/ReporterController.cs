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
using System.Globalization;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ReporterController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public ReporterController(DatabaseContext context)
        {
            _context = context;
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

        //Request Test:
        //"{\"PIRID\":null,\"CreationDate\":null,\"MadeByID\":null,\"Area\":\"\",\"PartNumber\":\"\",\"PartName\":\"\",\"DefectCategoryID\":null,\"SupplierID\":null,\"Inspected\":null,\"Reworked\":null,\"Rejected\":null,\"StaffID\":null,\"SentDate\":null,\"PIRSignedDate\":null,\"Judgement\":\"\",\"Date4D\":null,\"Status4D\":\"\",\"Date8D\":null,\"Status8D\":\"\",\"Sent\":\"\",\"Q3Days\":null,\"Q4Days\":null,\"PIRSignedDays\":null,\"Comments\":\"\"}"

        [HttpPost("GetExcelReport")]
        public async Task<IActionResult> GetExcelReportTest([FromBody] List<int> PIRIDs)
        {
            try
            {
                List<PIR> PIRs = _context.PIR.Include(u => u.MadeBy).Include(u => u.Staff).Include(p => p.Parts).ThenInclude(p => p.PartInfo)
                                .Include(p => p.Category).Include(p => p.Supplier).Include(t => t.TotalTally).Include(f => f.FollowUpLogs)
                                .Include(p => p.Plan).ThenInclude(p => p.InitialFile).Include(p => p.Plan).ThenInclude(p => p.FinalFile)
                                .Include(q => q.Q3).Include(c => c.Company).ThenInclude(c => c.Flags)
                                .Where(pir => PIRIDs.Contains(pir.PIRID)).ToList();

                DateTime date1, date2;
                var culture = new CultureInfo("es-MX");
                var templateUri = await _context.ResourceUris.Where(r => r.Name.Contains("Bitacora") && r.type.Contains("xlsx")).FirstOrDefaultAsync();
                string templatePath = templateUri.Uri;
                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet("PIR List");
                    var table = worksheet.Table("Table1");

                    var templateRowStyle = table.Row(3).Style;
                    int currentRow = table.LastRowUsed().RowNumber();
                    foreach (var pir in PIRs)
                    {
                        if (currentRow == 3)
                        {
                            // Insertar una nueva fila directamente después de la última fila estilizada
                            worksheet.Row(currentRow).Style = templateRowStyle;

                            worksheet.Cell(currentRow, 1).Value = pir.ControlNumber;
                            worksheet.Cell(currentRow, 2).Value = new DateTime(pir.Date.Year, pir.Date.Month, pir.Date.Day);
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
                            {
                                date1 = pir.Q3.FirstOrDefault().UploadDate;
                                worksheet.Cell(currentRow, 13).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }                               
                            else
                                worksheet.Cell(currentRow, 13).Value = "No 4D";
                            if (pir.Plan != null)
                            {
                                if (pir.Plan.FinalFile != null)
                                {
                                    date1 = pir.Plan.FinalFile.UploadDate;
                                    worksheet.Cell(currentRow, 14).Value = new DateTime(date1.Year,date1.Month,date1.Day);
                                }                                  
                                else if (pir.Plan.InitialFile != null)
                                {
                                    date1 = pir.Plan.InitialFile.UploadDate;
                                    worksheet.Cell(currentRow, 14).Value = new DateTime(date1.Year, date1.Date.Month, date1.Date.Day);
                                }
                                   
                                else
                                    worksheet.Cell(currentRow, 14).Value = "No 8D";
                            }
                            else
                                worksheet.Cell(currentRow, 14).Value = "No 8D";

                            //Revision COMPAS
                            if(GetStatusDate(true, 7, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 15).Value = "-";                              
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 7, pir), culture);                               
                                worksheet.Cell(currentRow, 15).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);                               
                            }
                            if(GetStatusDate(false, 7, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 16).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 7, pir), culture);
                                worksheet.Cell(currentRow, 16).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            worksheet.Cell(currentRow, 17).Value = await GetStatusTime(7, pir);
                            worksheet.Cell(currentRow, 18).Value = await GetTimeOut(7, pir);



                            //Revision Supplier
                            if (GetStatusDate(true, 3, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 19).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 3, pir), culture);
                                worksheet.Cell(currentRow, 19).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 3, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 20).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 3, pir), culture);
                                worksheet.Cell(currentRow, 20).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            worksheet.Cell(currentRow, 21).Value = await GetStatusTime(3, pir);
                            worksheet.Cell(currentRow, 22).Value = await GetTimeOut(3, pir);



                            //Creation of Documentation


                            if (GetStatusDate(true, 2, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 23).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 2, pir), culture);
                                worksheet.Cell(currentRow, 23).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 2, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 24).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 2, pir), culture);
                                worksheet.Cell(currentRow, 24).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            
                            worksheet.Cell(currentRow, 25).Value = await GetStatusTime(2, pir);
                            worksheet.Cell(currentRow, 26).Value = await GetTimeOut(2, pir);




                            //Documentation Review


                            if (GetStatusDate(true, 10, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 27).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 10, pir), culture);
                                worksheet.Cell(currentRow, 27).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 10, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 28).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 10, pir), culture);
                                worksheet.Cell(currentRow, 28).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            worksheet.Cell(currentRow, 29).Value = await GetStatusTime(10, pir);
                            worksheet.Cell(currentRow, 30).Value = await GetTimeOut(10, pir);
                            //Ready to Send Parts


                            if (GetStatusDate(true, 4, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 31).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 4, pir), culture);
                                worksheet.Cell(currentRow, 31).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 4, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 32).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 4, pir), culture);
                                worksheet.Cell(currentRow, 32).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            worksheet.Cell(currentRow, 33).Value = await GetStatusTime(4, pir);
                            worksheet.Cell(currentRow, 34).Value = await GetTimeOut(4, pir);
                            //Parts Sent


                            if (GetStatusDate(true, 5, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 35).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 5, pir), culture);
                                worksheet.Cell(currentRow, 35).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 5, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 36).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 5, pir), culture);
                                worksheet.Cell(currentRow, 36).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }                          
                            worksheet.Cell(currentRow, 37).Value = await GetStatusTime(5, pir);
                            worksheet.Cell(currentRow, 38).Value = await GetTimeOut(5, pir);
                            //Ready to Close



                            if (GetStatusDate(true, 6, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 39).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 6, pir), culture);
                                worksheet.Cell(currentRow, 39).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 6, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 40).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 6, pir), culture);
                                worksheet.Cell(currentRow, 40).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            worksheet.Cell(currentRow, 41).Value = await GetStatusTime(6, pir);
                            worksheet.Cell(currentRow, 42).Value = await GetTimeOut(6, pir);
                            //Closed


                            if (GetStatusDate(true, 11, pir) == "-")
                            {
                                worksheet.Cell(currentRow, 43).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 11, pir), culture);
                                worksheet.Cell(currentRow, 43).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }

                            worksheet.Cell(currentRow, 44).Value = GetCloseType(pir.CloseType);
                         
                        }
                        else
                        {
                            var newRow = table.DataRange.InsertRowsBelow(1).First();
                            newRow.Style = templateRowStyle;

                            newRow.Cell(1).Value = pir.ControlNumber;
                            newRow.Cell(2).Value = new DateTime(pir.Date.Year, pir.Date.Month, pir.Date.Day);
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
                            {
                                date1 = pir.Q3.FirstOrDefault().UploadDate;
                                worksheet.Cell(currentRow, 13).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            else
                                newRow.Cell(13).Value = "No 4D";
                            if (pir.Plan != null && pir.Plan.InitialFile != null)
                            {
                                date1 =pir.Plan.InitialFile.UploadDate;
                                worksheet.Cell(currentRow, 14).Value = new DateTime(date1.Year, date1.Date.Month, date1.Date.Day);
                            }
                            else
                                newRow.Cell(14).Value = "No 8D";


                            //Revision COMPAS


                            if (GetStatusDate(true, 7, pir) == "-")
                            {
                                newRow.Cell(15).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 7, pir), culture);
                                newRow.Cell(15).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 7, pir) == "-")
                            {
                                newRow.Cell(16).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 7, pir), culture);
                                newRow.Cell(16).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(17).Value = await GetStatusTime(7, pir);
                            newRow.Cell(18).Value = await GetTimeOut(7, pir);

                            //Revision Supplier


                            if (GetStatusDate(true, 3, pir) == "-")
                            {
                                newRow.Cell(19).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 3, pir), culture);
                                newRow.Cell(19).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 3, pir) == "-")
                            {
                                newRow.Cell(20).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 3, pir), culture);
                                newRow.Cell(20).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(21).Value = await GetStatusTime(3, pir);
                            newRow.Cell(22).Value = await GetTimeOut(3, pir);

                            //Creation of Documentation


                            if (GetStatusDate(true, 2, pir) == "-")
                            {
                                newRow.Cell(23).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 2, pir), culture);
                                newRow.Cell(23).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 2, pir) == "-")
                            {
                                newRow.Cell(24).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 2, pir), culture);
                                newRow.Cell(24).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(25).Value = await GetStatusTime(2, pir);
                            newRow.Cell(26).Value = await GetTimeOut(2, pir);
                            //Documentation Review


                            if (GetStatusDate(true, 10, pir) == "-")
                            {
                                newRow.Cell(27).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 10, pir), culture);
                                newRow.Cell(27).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 10, pir) == "-")
                            {
                                newRow.Cell(28).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 10, pir), culture);
                                newRow.Cell(28).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(29).Value = await GetStatusTime(10, pir);
                            newRow.Cell(30).Value = await GetTimeOut(10, pir);
                            //Ready to Send Parts


                            if (GetStatusDate(true, 4, pir) == "-")
                            {
                                newRow.Cell(31).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 4, pir), culture);
                                newRow.Cell(31).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 4, pir) == "-")
                            {
                                newRow.Cell(32).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 4, pir), culture);
                                newRow.Cell(32).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(33).Value = await GetStatusTime(4, pir);
                            newRow.Cell(34).Value = await GetTimeOut(4, pir);

                            //Parts Sent


                            if (GetStatusDate(true, 5, pir) == "-")
                            {
                                newRow.Cell(35).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 5, pir), culture);
                                newRow.Cell(35).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 5, pir) == "-")
                            {
                                newRow.Cell(36).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 5, pir), culture);
                                newRow.Cell(36).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(37).Value = await GetStatusTime(5, pir);
                            newRow.Cell(38).Value = await GetTimeOut(5, pir);

                            //Ready to Close


                            if (GetStatusDate(true, 6, pir) == "-")
                            {
                                newRow.Cell(39).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 6, pir), culture);
                                newRow.Cell(39).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }
                            if (GetStatusDate(false, 6, pir) == "-")
                            {
                                newRow.Cell(40).Value = "-";
                            }
                            else
                            {
                                date2 = DateTime.Parse(GetStatusDate(false, 6, pir), culture);
                                newRow.Cell(40).Value = new DateTime(date2.Date.Year, date2.Date.Month, date2.Date.Day);
                            }
                            newRow.Cell(41).Value = await GetStatusTime(6, pir);
                            newRow.Cell(42).Value = await GetTimeOut(6, pir);
                            //Closed


                            if (GetStatusDate(true, 11, pir) == "-")
                            {
                                newRow.Cell(43).Value = "-";
                            }
                            else
                            {
                                date1 = DateTime.Parse(GetStatusDate(true, 11, pir), culture);
                                newRow.Cell(43).Value = new DateTime(date1.Date.Year, date1.Date.Month, date1.Date.Day);
                            }

                            newRow.Cell(44).Value = GetCloseType(pir.CloseType);
                           
                        }
                        //date format
                        worksheet.Column(2).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(13).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(14).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(15).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(16).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(19).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(20).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(23).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(24).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(27).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(28).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(31).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(32).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(35).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(36).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(39).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(40).Style.DateFormat.SetFormat("dd/MM/yyyy");
                        worksheet.Column(43).Style.DateFormat.SetFormat("dd/MM/yyyy");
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

        [HttpGet("FormatDate")]
        public string FormatDate(DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd/MM/yyyy") : "-";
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

        [HttpGet("GetCloseType")]
        private string GetCloseType(int closeType)
        {
            switch (closeType)
            {
                case 1: return "PIR Closed / NTF (Not trouble found)";
                case 2: return "PIR Closed / Root cause confirmed";
                case 3: return "PIR Closed / Not supplier concern";
                case 4: return "PIR Closed / Internal";
                default: return "-";
            }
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
                return "-";
            else
            {
                int days = (int)time / 24;
                return days.ToString() + " Days";
            }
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
                        case 0: time = new AlertTimeLimit(); time.OnTime = 0; break;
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
                case 6: time = await _context.AlertTimeLimits.FirstOrDefaultAsync(a => a.AlertTimeID == 25); break;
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
                return "-";

            int duration = 0;
            string result = string.Empty;
            try
            {
                if (pir.FollowUpLogs == null)
                    return "-";

                var FollowUp = pir.FollowUpLogs.LastOrDefault(s => s.FollowUpStatus == status);
                if (FollowUp == null)
                    return "-";

                if (pir.FollowUpStatus == status)
                {
                    duration = (int)(DateTime.Now - FollowUp.InitialDate).TotalHours;
                    duration = duration - (int)time;

                    int actualDays = duration / 24;

                    if (actualDays < 0)
                        return "-";

                    result = $"{actualDays} Days";

                    return result;
                }

                duration = (int)(FollowUp.EndDate.Value - FollowUp.InitialDate).TotalHours;
                if (time == null)
                    return "Error";

                duration = duration - (int)time;

                int days = duration / 24;

                if (days < 0)
                    return "-";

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
