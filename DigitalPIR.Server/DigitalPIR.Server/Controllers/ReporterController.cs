using DigitalPIR.Server.DTOs.ReporterDTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office.CustomUI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        [HttpGet("GetTimingStatusReport")]
        public async Task<int> GetTimingStatusReport(PIR pir)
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
    }
}
