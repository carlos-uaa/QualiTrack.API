using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.DTOs.SortReportsDtos;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Services.Extensions;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SortingReportsController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        public SortingReportsController(DatabaseContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet("{id}", Name = "getSortReport")]
        public async Task<ActionResult<SortReport>> Details(int? id)
        {
            if (id == null || context.SortReports == null)
            {
                return NotFound();
            }

            var sortingReport = await context.SortReports
                .Include(e => e.PQAStaff)
                .Include(e => e.Supplier)
                .Include(e => e.Group)
                .Include(e => e.ReportEntries)
                .Include(e => e.PIR)
                .Include(e => e.NGTicket)
                .Where(e => e.IsActive == true)
                .FirstOrDefaultAsync(e => e.ReporttID == id);
            if (sortingReport == null)
            {
                return NotFound();
            }

            return sortingReport;
        }

        [HttpGet]
        public async Task<ActionResult<List<SortReport>>> GetReports(int page, int size, int? sortO, string? sortL, string? filter, DateTime? start, DateTime? end)
        {
            Expression<Func<SortReport, object>>? keySelectorExp = BuildKeySelector<SortReport>(sortL);
            sortO ??= 2;
            List<SortReportPaginationElementDto> reports = new List<SortReportPaginationElementDto>();

            int Total = await context.SortReports.Where(p => p.IsActive).Where(p => start == null || (p.Date >= start))
                .Where(p => end == null || (p.Date <= end))
                .Where(p => filter == null
                || p.ControlNumber.IndexOf(filter) > -1
                || (p.PQAStaff != null && p.PQAStaff.DisplayName.IndexOf(filter) > -1)
                || (!string.IsNullOrEmpty(p.SupplierStaffName) && p.SupplierStaffName.IndexOf(filter) > -1)
                    || (p.SortingMotive == 1 && "C-aves".IndexOf(filter) > -1)
                    || (p.SortingMotive == 2 && "CAT".IndexOf(filter) > -1)
                    || (p.SortingMotive == 3 && "Carry Back".IndexOf(filter) > -1)
                    || (p.SortingMotive == 4 && "Incoming".IndexOf(filter) > -1)
                ).CountAsync();

            reports = await context.SortReports
                .Where(p => p.IsActive == true)
                .Where(p => start == null || (p.Date >= start))
                .Where(p => end == null || (p.Date <= end))
                .Where(p => filter == null
                    || p.ControlNumber.IndexOf(filter) > -1
                    || (p.PQAStaff != null && p.PQAStaff.DisplayName.IndexOf(filter) > -1)
                    || (!string.IsNullOrEmpty(p.SupplierStaffName) && p.SupplierStaffName.IndexOf(filter) > -1)
                    || (p.SortingMotive == 1 && "C-aves".IndexOf(filter) > -1)
                    || (p.SortingMotive == 2 && "CAT".IndexOf(filter) > -1)
                    || (p.SortingMotive == 3 && "Carry Back".IndexOf(filter) > -1)
                    || (p.SortingMotive == 4 && "Incoming".IndexOf(filter) > -1)
                )
                .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.ReporttID)
                .Skip((page - 1) * (int)size)
                .Take((int)size)
                .Select(s => new SortReportPaginationElementDto
                {
                    ReporttID = s.ReporttID,
                    ControlNumber = s.ControlNumber,
                    PQAStaff = new SortReportStaffDto { UserID = s.PQAStaff.UserID, DisplayName = s.PQAStaff.DisplayName, ID = s.PQAStaff.ID },
                    Date = s.Date,
                    Supplier = new SortReportSupplierDto { SupplierID = s.Supplier.SupplierID, SupplierName = s.Supplier.SupplierName },
                    SortingMotive = s.SortingMotive,
                    Group = s.Group,
                    SupplierStaffName = s.SupplierStaffName,
                    SupplierStaffPhone = s.SupplierStaffPhone,
                    SortingCompany = s.SortingCompany,
                    SortingStaffName = s.SortingStaffName,
                    SortingStaffPhone = s.SortingStaffPhone,
                    InspectionReason = s.InspectionReason,
                    ReportEntries = s.ReportEntries.Select(item => new ReportEntryPaginationDto { Id = item.Id, PartName = item.PartName, PartNumber = item.PartNumber }).ToList(),
                    PIR = s.PIR != null? new SortReportPIR { PIRID = s.PIR.PIRID, ControlNumber = s.PIR.ControlNumber }: null,
                    NGTicket = s.NGTicket != null? new SortReportNGTicket { TicketID = s.NGTicket.TicketID, ControlNumber = s.NGTicket.ControlNumber }: null
                }).ToListAsync();



            return Ok(new SortReportPaginationDto
            {
                SortReports = reports,
                TotalCount = Total
            });
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post(SortingReportDto request)
        {
            PIR? pir = null;
            NGTicket? ticket = null;
            Models.Groups group = new Models.Groups();
            string? suppName = null;
            string? suppPhone = null;
            Models.Users pqa = await context.Users.FirstOrDefaultAsync(u => u.UserID == request.PQAStaffID);
            Supplier supp = await context.Suppliers.FirstOrDefaultAsync(u => u.SupplierID == request.SupplierID);

            if (request.PIRID != 0 && request.ControlNumber != null)
            {
                pir = await context.PIR.FirstOrDefaultAsync(u => u.PIRID == request.PIRID);
            }
            if (request.NGTicketID != 0 && request.ControlNumber != null)
            {
                ticket = await context.NGTickets.FirstOrDefaultAsync(u => u.TicketID == request.NGTicketID);
            }
            if (request.SupplierStaffName != null && request.SupplierStaffName.Length > 0)
            {
                suppName = request.SupplierStaffName;
            }
            if (request.SupplierStaffPhone != null && request.SupplierStaffPhone.Length > 0)
            {
                suppPhone = request.SupplierStaffPhone;
            }
            group = await context.Groups.FirstOrDefaultAsync(u => u.GroupID == request.GroupID);


            try
            {
                SortReport sortReport = new SortReport
                {
                    ControlNumber = request.ControlNumber,
                    PQAStaff = pqa,
                    Date = request.Date,
                    Supplier = supp,
                    SortingMotive = request.SortingMotive,
                    Group = group,
                    SupplierStaffName = suppName,
                    SupplierStaffPhone = suppPhone,
                    SortingCompany = request.SortingCompany,
                    InspectionReason = request.InspectionReason,
                    PIR = pir,
                    NGTicket = ticket,
                    ReportEntries = new List<ReportEntry>(),

                };

                foreach (var item in request.ReportEntries)
                {
                    sortReport.ReportEntries.Add(item);
                }

                string year;
                string consecutive = "";
                string LastCN = "";
                string LastCNyear = "";
                int LastCNInt = 0;

                year = request.Date.ToString("yy");

                if (context.SortReports.Count(p=> p.ControlNumber.Substring(2, 2).Contains(year) && p.IsActive == true) != 0)
                {
                    LastCN = LastCN + context.SortReports.Where(p => p.ControlNumber.Length > 6 && p.ControlNumber.Substring(2, 2).Contains(year)).OrderBy(p => p.ControlNumber.Substring(7, 4)).Last().ControlNumber;

                    if (LastCN != "")
                    {
                        string[] LastConsecutive = LastCN.Split("-");
                        //LastConsecutive = LastCN.Substring(6, 9);
                        LastCNInt = Int32.Parse(LastConsecutive[1]);
                        LastCNInt++;
                        consecutive = "-" + LastCNInt.ToString().PadLeft(4, '0');
                    }
                    else
                    {
                        consecutive = "-0001";
                    }
                }
                else
                {
                    consecutive = "-0001";
                }

                sortReport.ControlNumber = sortReport.ControlNumber + consecutive;

                context.SortReports.Add(sortReport);
                await context.SaveChangesAsync();
                return sortReport.ReporttID;
            }
            catch (Exception ex)
            {
                return 404;
            }
        }

        [HttpPut]
        [EnableCors]
        public async Task<ActionResult<int>> EditSortingReport(SortingReportDto request)
        {
            SortReport sortReport = await context.SortReports
                .Include(e => e.PQAStaff)
                .Include(e => e.Supplier)
                .Include(e => e.Group)
                .Include(e => e.ReportEntries)
                .Include(e => e.PIR)
                .Include(e => e.NGTicket)
                .FirstOrDefaultAsync(r => r.ReporttID == request.ReportID);

            PIR? pir = null;
            NGTicket? ticket = null;
            Models.Groups group = new Models.Groups();
            string? suppName = null;
            string? suppPhone = null;
            Models.Users pqa = await context.Users.FirstOrDefaultAsync(u => u.UserID == request.PQAStaffID);
            Supplier supp = await context.Suppliers.FirstOrDefaultAsync(u => u.SupplierID == request.SupplierID);

            if (request.PIRID != 0 && request.PIRID != null)
            {
                pir = await context.PIR.FirstOrDefaultAsync(u => u.PIRID == request.PIRID);
            }
            if (request.NGTicketID != 0 && request.NGTicketID != null)
            {
                ticket = await context.NGTickets.FirstOrDefaultAsync(u => u.TicketID == request.NGTicketID);
            }
            if (request.SupplierStaffName != null && request.SupplierStaffName.Length > 0)
            {
                suppName = request.SupplierStaffName;
            }
            if (request.SupplierStaffPhone != null && request.SupplierStaffPhone.Length > 0)
            {
                suppPhone = request.SupplierStaffPhone;
            }
            group = await context.Groups.FirstOrDefaultAsync(u => u.GroupID == request.GroupID);

            try
            {
                sortReport.ControlNumber = request.ControlNumber;
                sortReport.PQAStaff = pqa;
                sortReport.Date = request.Date;
                sortReport.Supplier = supp;
                sortReport.SortingMotive = request.SortingMotive;
                sortReport.Group = group;
                sortReport.SupplierStaffName = suppName;
                sortReport.SupplierStaffPhone = suppPhone;
                sortReport.SortingCompany = request.SortingCompany;
                sortReport.InspectionReason = request.InspectionReason;
                sortReport.PIR = pir;
                sortReport.NGTicket = ticket;
                sortReport.ReportEntries = request.ReportEntries;
                sortReport.ReportEntries = new List<ReportEntry>();

                foreach (var item in request.ReportEntries)
                {
                    ReportEntry report = await context.ReportEntries.FirstOrDefaultAsync(e => e.Id == item.Id);
                    if (report != null)
                    {
                        report.PartName = item.PartName;
                        report.PartNumber = item.PartNumber;
                        report.DateDeliverd = item.DateDeliverd;
                        report.DateRecived = item.DateRecived;
                        report.InspectionBegining = item.InspectionBegining;
                        report.InspectionEnding = item.InspectionEnding;
                        report.Repetition = item.Repetition;
                        report.InspectedMaterial = item.InspectedMaterial;
                        report.MaterialOk = item.MaterialOk;
                        report.MaterialNG = item.MaterialNG;
                        report.MaterialRW = item.MaterialRW;
                        report.PendingMat = item.PendingMat;
                        report.TotalOk = item.TotalOk;
                        report.PartDefect = item.PartDefect;
                        report.Inspector = item.Inspector;
                        report.RAN = item.RAN;

                        context.Entry(report).State = EntityState.Modified;
                        sortReport.ReportEntries.Add(report);
                    }
                    else
                    {
                        var entry = new ReportEntry();
                        entry = mapper.Map<ReportEntry>(item);
                        sortReport.ReportEntries.Add(entry);
                    }
                }

                context.SortReports.Entry(sortReport).State = EntityState.Modified;
                await context.SaveChangesAsync();
                return sortReport.ReporttID;
            }
            catch (Exception ex)
            {
                return 404;
            }
        }

        [HttpPatch("Relate")]
        [EnableCors]
        public async Task<ActionResult<int>> MakeRelation(RelateDto request)
        {
            SortReport sortReport = await context.SortReports.FirstOrDefaultAsync(r => r.ReporttID == request.reportID);
            if(request.typo == 1)
            {
                PIR pir = await context.PIR
                .Include(e => e.Category)
                .Include(e => e.Company)
                .Include(e => e.Company.Flags)
                .Include(e => e.CompanyStaff)
                .Include(e => e.Staff)
                .Include(e => e.MadeBy)
                .Include(e => e.Model)
                .Include(e => e.Resources)
                .Include(e => e.ShippingInformation)
                .Include(e => e.Supplier)
                .Include(e => e.Resources)
                .Include(e => e.Attachments)
                .Include(e => e.Documentation)
                .Include(e => e.HistoryGroup)
                .Include(e => e.Ticket)
                .Include(e => e.Transport)
                .Include(e => e.Supplier.Contacts)
                .Include(e => e.Parts)
                .ThenInclude(e => e.PartInfo)
                .FirstOrDefaultAsync(p => p.PIRID == request.relationID);
                if (pir != null)
                {
                    sortReport.PIR = pir;
                    if (pir.Ticket != null && sortReport.NGTicket == null)
                    {
                        sortReport.NGTicket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == pir.Ticket.TicketID);
                        context.SortReports.Entry(sortReport).State = EntityState.Modified;
                        await context.SaveChangesAsync();
                        return 1;
                    }
                    context.SortReports.Entry(sortReport).State = EntityState.Modified;
                    await context.SaveChangesAsync();
                    return 0;
                }
                else
                {
                    return 404;
                }
            }
            else if (request.typo == 2)
            {
                NGTicket ticket = await context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == request.relationID);
                if(ticket != null)
                {
                    sortReport.NGTicket = ticket;
                    if(ticket.PIR != null && sortReport.PIR == null)
                    {
                        sortReport.PIR = await context.PIR
                        .Include(e => e.Category)
                        .Include(e => e.Company)
                        .Include(e => e.Company.Flags)
                        .Include(e => e.CompanyStaff)
                        .Include(e => e.Staff)
                        .Include(e => e.MadeBy)
                        .Include(e => e.Model)
                        .Include(e => e.Resources)
                        .Include(e => e.ShippingInformation)
                        .Include(e => e.Supplier)
                        .Include(e => e.Resources)
                        .Include(e => e.Attachments)
                        .Include(e => e.Documentation)
                        .Include(e => e.HistoryGroup)
                        .Include(e => e.Ticket)
                        .Include(e => e.Transport)
                        .Include(e => e.Supplier.Contacts)
                        .Include(e => e.Parts)
                        .ThenInclude(e => e.PartInfo)
                        .FirstOrDefaultAsync(p => p.PIRID == ticket.PIR.PIRID);
                        context.SortReports.Entry(sortReport).State = EntityState.Modified;
                        await context.SaveChangesAsync();
                        return 1;
                    }
                    context.SortReports.Entry(sortReport).State = EntityState.Modified;
                    await context.SaveChangesAsync();
                    return 0;
                }
                else
                {
                    return 404;
                }
            }
            else { return 400; }
        }
        
        [HttpDelete("LogicDelete/{id}")]
        [EnableCors]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var report = await context.SortReports.Include(e => e.ReportEntries).FirstOrDefaultAsync(p => p.ReporttID == id);

            report.IsActive = false;

            context.Entry(report);
            await context.SaveChangesAsync();

            return Ok();
        }
        
        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var report = await context.SortReports.Include(e => e.ReportEntries).FirstOrDefaultAsync(p => p.ReporttID == id);

            context.Remove(report);
            await context.SaveChangesAsync();

            return Ok();
        }

        protected static Expression<Func<T, object>>? BuildKeySelector<T>(string? label)
        {
            var paramExp = Expression.Parameter(typeof(T));

            MemberExpression? propExp;
            UnaryExpression? convertedExp;
            Expression<Func<T, object>>? keySelectorExp = null;

            switch (label)
            {
                case "cn_field":
                    propExp = Expression.PropertyOrField(paramExp, "ControlNumber");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "sn_field":
                    propExp = Expression.PropertyOrField(paramExp, "SupplierStaffName");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "ps_field":
                    propExp = Expression.PropertyOrField(paramExp, "PQAStaff");
                    var innerPropExp = Expression.PropertyOrField(propExp, "DisplayName");
                    convertedExp = Expression.Convert(innerPropExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "dt_field":
                    propExp = Expression.PropertyOrField(paramExp, "Date");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "sr_field":
                    propExp = Expression.PropertyOrField(paramExp, "SortingMotive");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                default:
                    propExp = Expression.PropertyOrField(paramExp, "ReporttID");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
            }
            return keySelectorExp;
        }
    }

    public class RelateDto
    {
        public int typo { get; set; }
        public int relationID { get; set; }
        public int reportID { get; set; }
    }
}
