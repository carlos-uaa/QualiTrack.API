using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.DTOs;
using DocumentFormat.OpenXml.InkML;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Cors;
using DocumentFormat.OpenXml.Vml.Office;
using System.Net;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using Azure;
using DocumentFormat.OpenXml.Math;
using System.Linq.Expressions;
using DigitalPIR.Server.Services.Extensions;
using DocumentFormat.OpenXml.Bibliography;
using System.IO;
using Microsoft.AspNetCore.Routing.Constraints;
using static System.Net.WebRequestMethods;
using DigitalPIR.Server.Configurations;
using Microsoft.Extensions.Options;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NGTicketsController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly AppSettings _appSettings;
        private readonly HttpClient http;

        public NGTicketsController(DatabaseContext context, IWebHostEnvironment env, IOptions<AppSettings> appSettings, HttpClient http)
        {
            _context = context;
            _env = env;
            _appSettings = appSettings.Value;
            this.http = http;
        }

        // GET: NGTickets
        [HttpGet]
        public async Task<ActionResult<NGtktPaginationDto>> Index(int uid, int page, double entries, int? sortO, string? sortL, string? filter, DateTime? start, DateTime? end)
        {
            Expression<Func<NGTicket, object>>? keySelectorExp = BuildKeySelector<NGTicket>(sortL);
            List<NgTktDto> tickets = new List<NgTktDto>();
            int Total;

            Users user = await _context.Users.Include(p => p.UserType).ThenInclude(p => p.NgTicketsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.NgTicketsExtras).FirstOrDefaultAsync(p => p.UserID == uid);

            Total = _context.NGTickets.Include(p=>p.To).Include(p => p.Staff).Include(p=>p.MadeBy).Where(p => p.IsActive == true)
                .Where(p => ((user.UserType.NgTicketsExtras.CanAnalyzeNgTickets && p.Staff.UserID == uid) || p.To.Find(p=>p.UserID == uid) != null && p.Status != 0)
                || (user.UserType.NgTicketsPermits.Create && p.MadeBy.UserID == uid))
                .Where(p => start == null || (p.JudgeDate >= start || p.MovePartsDate >= start))
                .Where(p => end == null || (p.JudgeDate <= end || p.MovePartsDate <= end))
                .Where(p => filter == null
                || p.Part.IndexOf(filter) > -1
                || p.Model.IndexOf(filter) > -1
                || (p.MadeBy != null && p.MadeBy.DisplayName.IndexOf(filter) > -1)
                || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)).Count();


            tickets = await _context.NGTickets.Include(p => p.To).Include(p => p.Staff).Include(p => p.MadeBy).Where(p => p.IsActive == true)
                .Where(p => ((user.UserType.NgTicketsExtras.CanAnalyzeNgTickets && p.Staff.UserID == uid) || p.To.Find(p => p.UserID == uid) != null && p.Status != 0)
                || (user.UserType.NgTicketsPermits.Create && p.MadeBy.UserID == uid))
                .Where(p => start == null || (p.JudgeDate >= start || p.MovePartsDate >= start))
                .Where(p => end == null || (p.JudgeDate <= end || p.MovePartsDate <= end))
                .Where(p => filter == null
                || p.Part.IndexOf(filter) > -1
                || p.Model.IndexOf(filter) > -1
                || (p.MadeBy != null && p.MadeBy.DisplayName.IndexOf(filter) > -1)
                || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1))
                .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p=>p.TicketID)
                .Skip((page - 1) * (int)entries)
                .Take((int)entries)
                .Select(s => new NgTktDto
                {
                    TicketID = s.TicketID,
                    ControlNumber = s.ControlNumber,
                    To = s.To != null ? s.To.Select(t=> new UsrPrtStsResp { DisplayName=t.DisplayName, UserID = t.UserID }).ToList() : null,
                    Status = s.Status,
                    Part = s.Part,
                    Judgement = s.Judgement,
                    MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                    Staff = s.Staff != null ? new UsrPrtStsResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName } : null,
                    Model = s.Model,
                    JudgeDate = s.JudgeDate,
                    MovePartsDate = s.MovePartsDate,
                    PIR = s.PIR
                }).ToListAsync();

            return Ok(new NGtktPaginationDto
            {
                Tickets = tickets,
                TotalCount = Total
            });
        }

        // GET: NGTickets/Details/5
        [HttpGet("All")]
        public async Task<ActionResult<NGtktPaginationDto>> GetAll(int page, double entries, int? sortO, string? sortL, string? filter, DateTime? start, DateTime? end)
        {
            Expression<Func<NGTicket, object>>? keySelectorExp = BuildKeySelector<NGTicket>(sortL);
            int Total;

            List<NgTktDto> tickets;

            if (filter != null)
            {
                Total = _context.NGTickets.
                    Where(p => p.IsActive == true)
                    .Where(p => start == null || (p.JudgeDate >= start || p.MovePartsDate >= start))
                    .Where(p => end == null || (p.JudgeDate <= end || p.MovePartsDate <= end))
                    .Where(p => p.Part.IndexOf(filter) > -1
                    || p.Model.IndexOf(filter) > -1
                    || (p.MadeBy != null && p.MadeBy.DisplayName.IndexOf(filter) > -1)
                    || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)).Count();

                tickets = await _context.NGTickets.Include(p => p.To).
                    Where(p => p.IsActive == true)
                    .Where(p=> start == null || (p.JudgeDate >= start || p.MovePartsDate >= start))
                    .Where(p=> end == null || (p.JudgeDate <= end || p.MovePartsDate <= end))
                    .Where(p => p.Part.IndexOf(filter) > -1
                    || p.Model.IndexOf(filter) > -1
                    || (p.MadeBy != null && p.MadeBy.DisplayName.IndexOf(filter) > -1)
                    || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1))
                    .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.TicketID)
                    .Skip((page - 1) * (int)entries)
                    .Take((int)entries)
                    .Select(s => new NgTktDto {
                        TicketID = s.TicketID,
                        ControlNumber = s.ControlNumber,
                        To = s.To != null ? s.To.Select(t => new UsrPrtStsResp { DisplayName = t.DisplayName, UserID = t.UserID }).ToList() : null,
                        Status = s.Status,
                        Part = s.Part,
                        Judgement = s.Judgement,
                        MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                        Staff = s.Staff != null ? new UsrPrtStsResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName } : null,
                        Model = s.Model,
                        JudgeDate = s.JudgeDate,
                        MovePartsDate = s.MovePartsDate,
                        PIR = s.PIR
                    })
                    .AsNoTracking()
                    .ToListAsync();
            }
            else
            {
                Total = _context.NGTickets
                    .Where(p => p.IsActive == true)
                    .Where(p => start == null || (p.JudgeDate >= start || p.MovePartsDate >= start))
                    .Where(p => end == null || (p.JudgeDate <= end || p.MovePartsDate <= end)).Count();
                tickets = await _context.NGTickets
                    .Where(p => p.IsActive == true)
                    .Where(p => start == null || (p.JudgeDate >= start || p.MovePartsDate >= start))
                    .Where(p => end == null || (p.JudgeDate <= end || p.MovePartsDate <= end))
                    .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.TicketID)
                    .Skip((page - 1) * (int)entries)
                    .Take((int)entries)
                    .Select(s => new NgTktDto
                    {
                        TicketID = s.TicketID,
                        ControlNumber = s.ControlNumber,
                        To = s.To != null ? s.To.Select(t => new UsrPrtStsResp { DisplayName = t.DisplayName, UserID = t.UserID }).ToList() : null,
                        Status = s.Status,
                        Part = s.Part,
                        Judgement = s.Judgement,
                        MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                        Staff = s.Staff != null ? new UsrPrtStsResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName } : null,
                        Model = s.Model,
                        JudgeDate = s.JudgeDate,
                        MovePartsDate = s.MovePartsDate,
                        PIR = s.PIR
                    })
                    .AsNoTracking()
                    .ToListAsync();
            }

            return Ok(new NGtktPaginationDto
            {
                Tickets = tickets,
                TotalCount = Total
            });
        }

        [HttpGet("AllReady")]
        public async Task<ActionResult<NGtktPaginationDto>> GetAllReady(int page, double entries, int? sortO, string? sortL, string? filter, DateTime? start, DateTime? end)
        {
            int Total; //0 draft - 1 sent - 2 move
            Expression<Func<NGTicket, object>>? keySelectorExp = BuildKeySelector<NGTicket>(sortL);
            List<NgTktDto> tickets;

            if (filter != null)
            {
                Total = _context.NGTickets.
                    Where(p => p.IsActive == true)
                    .Where(p => p.Status == 2)
                    .Where(p => start == null || p.MovePartsDate >= start)
                    .Where(p => end == null || p.MovePartsDate <= end)
                    .Where(p => p.Part.IndexOf(filter) > -1
                    || p.Model.IndexOf(filter) > -1
                    || (p.MadeBy != null && p.MadeBy.DisplayName.IndexOf(filter) > -1)
                    || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)
                    || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)).Count();

                tickets = await _context.NGTickets.
                    Where(p => p.IsActive == true)
                    .Where(p=>p.Status == 2)
                    .Where(p => start == null || p.MovePartsDate >= start)
                    .Where(p => end == null || p.MovePartsDate <= end)
                    .Where(p => p.Part.IndexOf(filter) > -1
                    || p.Model.IndexOf(filter) > -1
                    || (p.MadeBy != null && p.MadeBy.DisplayName.IndexOf(filter) > -1)
                    || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1)
                    || (p.Staff != null && p.Staff.DisplayName.IndexOf(filter) > -1))
                    .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.TicketID)
                    .Skip((page - 1) * (int)entries)
                    .Take((int)entries)
                    .Select(s => new NgTktDto
                    {
                        TicketID = s.TicketID,
                        ControlNumber = s.ControlNumber,
                        To = s.To != null ? s.To.Select(t => new UsrPrtStsResp { DisplayName = t.DisplayName, UserID = t.UserID }).ToList() : null,
                        Status = s.Status,
                        Part = s.Part,
                        Judgement = s.Judgement,
                        MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                        Staff = s.Staff != null ? new UsrPrtStsResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName } : null,
                        Model = s.Model,
                        JudgeDate = s.JudgeDate,
                        MovePartsDate = s.MovePartsDate,
                        PIR = s.PIR
                    })
                    .AsNoTracking()
                    .ToListAsync();
            }
            else
            {
                Total = _context.NGTickets
                    .Where(p => p.IsActive == true)
                    .Where(p => p.Status == 2)
                    .Where(p => start == null || p.MovePartsDate >= start)
                    .Where(p => end == null || p.MovePartsDate <= end).Count();
                tickets = await _context.NGTickets
                    .Where(p => p.IsActive == true)
                    .Where(p=>p.Status == 2)
                    .Where(p => start == null || p.MovePartsDate >= start)
                    .Where(p => end == null || p.MovePartsDate <= end)
                    .OrderByDynamic(keySelectorExp, sortO).ThenByDescending(p => p.TicketID)
                    .Skip((page - 1) * (int)entries)
                    .Take((int)entries)
                    .Select(s => new NgTktDto
                    {
                        TicketID = s.TicketID,
                        ControlNumber = s.ControlNumber,
                        To = s.To != null ? s.To.Select(t => new UsrPrtStsResp { DisplayName = t.DisplayName, UserID = t.UserID }).ToList() : null,
                        Status = s.Status,
                        Part = s.Part,
                        Judgement = s.Judgement,
                        MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                        Staff = s.Staff != null ? new UsrPrtStsResp { UserID = s.Staff.UserID, DisplayName = s.Staff.DisplayName } : null,
                        Model = s.Model,
                        JudgeDate = s.JudgeDate,
                        MovePartsDate = s.MovePartsDate,
                        PIR = s.PIR
                    })
                    .AsNoTracking()
                    .ToListAsync();
            }

            return Ok(new NGtktPaginationDto
            {
                Tickets = tickets,
                TotalCount = Total
            });
        }

        [HttpGet("TicketCNumber/{modelCode}")]
        public async Task<ActionResult<List<NgTktDto?>>> GetForRelateToPir(string modelCode, string? filter)
        {
            if (string.IsNullOrEmpty(filter))
                return await _context.NGTickets.Include(p => p.PIR)
                                        .Where(e => e.IsActive == true)
                                        .Where(p => p.Model == modelCode)
                                        .Take(15)
                                        .Select(s => new NgTktDto
                                        {
                                            ControlNumber = s.ControlNumber,
                                            TicketID = s.TicketID,
                                            Status = s.Status,
                                            Part = s.Part,
                                            MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                                            Judgement = s.Judgement,
                                            Model = s.Model,
                                            JudgeDate = s.JudgeDate,
                                        })
                                        .ToListAsync();
            else
                return await _context.NGTickets.Include(p => p.PIR)
                                        .Where(e => e.IsActive == true)
                                        .Where(p => p.Model == modelCode)
                                        .Where(e => e.ControlNumber.IndexOf(filter) > -1)
                                        .Take(15)
                                        .Select(s => new NgTktDto
                                        {
                                            ControlNumber = s.ControlNumber,
                                            TicketID = s.TicketID,
                                            Status = s.Status,
                                            Part = s.Part,
                                            MadeBy = s.MadeBy != null ? new UsrPrtStsResp { UserID = s.MadeBy.UserID, DisplayName = s.MadeBy.DisplayName } : null,
                                            Judgement = s.Judgement,
                                            Model = s.Model,
                                            JudgeDate = s.JudgeDate,
                                        })
                                        .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<NGTicket>> Details(int? id)
        {
            if (id == null || _context.NGTickets == null)
            {
                return NotFound();
            }

            var nGTicket = await _context.NGTickets.Include(p=>p.Evidence).Include(p=>p.File4M).Include(p=>p.Attachments).Include(p=>p.RejectionEvidence)
                .Include(p=>p.To).Include(p => p.MadeBy).Include(p => p.Lider).Include(p => p.Staff).Include(p => p.PIR)
                .FirstOrDefaultAsync(m => m.TicketID == id);

            if (nGTicket == null)
            {
                return NotFound();
            }

            return Ok(nGTicket);
        }


        // GET: NGTickets/Create
        [HttpPost]
        public async Task<ActionResult> Create([FromForm]NgTktPostDto tkt)
        {

            string year = DateTime.Today.ToString("yy");
            string consecutive = "";
            string LastCN = "";
            int LastCNInt = 0;

            if (tkt.Status != 0)
            {
                if (_context.NGTickets.Where(p => p.Status != 0 && p.IsActive == true && p.ControlNumber != null && p.ControlNumber.Substring(2, 2).Contains(year)).Count() != 0)
                {
                    LastCN = LastCN + _context.NGTickets.Where(p => p.ControlNumber.Length > 6 && p.ControlNumber.Substring(2, 2).Contains(year) && p.Status != 0 && p.IsActive == true).OrderBy(p => p.ControlNumber.Substring(7, 4)).Last().ControlNumber;

                    if(LastCN != "")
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
            }
            else
            {
                if (_context.NGTickets.Where(p => p.Status == 0 && p.IsActive == true).Any())
                {
                    string lastConsecutive = _context.NGTickets.OrderBy(p => p.ControlNumber).LastOrDefault(p => p.Status == 0 && p.IsActive==true).ControlNumber.Split("_Draft")[1];
                    int lsCn = Int32.Parse(lastConsecutive);
                    lsCn++;
                    consecutive = "_Draft" + lsCn;
                }
                else
                {
                    consecutive = "_Draft1";
                }
            }

            tkt.ControlNumber = tkt.ControlNumber + consecutive;
            
            var entry = new NGTicket
            {
                ControlNumber = tkt.ControlNumber,
                Part = tkt.Part,
                Status = tkt.Status,
                Model = tkt.Model,
                JudgeDate = tkt.JudgeDate,
                MadeBy = tkt.MadeBy != null ? await _context.Users.FirstOrDefaultAsync(p => p.UserID == tkt.MadeBy) : null,
                Staff = tkt.Staff != null ? await _context.Users.FirstOrDefaultAsync(p => p.UserID == tkt.Staff) : null,
                Lider = tkt.Lider != null ? await _context.Users.FirstOrDefaultAsync(p => p.UserID == tkt.Lider) : null,
                To = tkt.To != null ? await _context.Users.Where(p => tkt.To.Contains(p.UserID)).ToListAsync() : null,
            };

            if (tkt.Evidence != null)
            {
                string dbFilePath = "";
                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    string directory = System.IO.Path.Combine("NgTicketsMedia", tkt.ControlNumber);
                    string dbPath = $"{http.BaseAddress.OriginalString}NgTicketsMedia/{tkt.ControlNumber}";
                    string basePath = Path.Combine("wwwroot", directory);

                    dbFilePath = dbPath + $"/{tkt.Evidence.FileName}";

                    using var content = new MultipartFormDataContent();
                    var fileContent = new StreamContent(tkt.Evidence.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.Evidence.ContentType);

                    content.Add(content: new StringContent(basePath), name: "dir");
                    content.Add(
                        content: fileContent,
                        name: "file",
                        fileName: tkt.Evidence.FileName
                    );

                    var response = await http.PostAsync("ServerFiles/Save", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading evidence file");
                    }
                }
                else
                {
                    string filesPath = System.IO.Path.Combine(_appSettings.FilePath, "NgTicketsMedia");
                    string host = Request.Host.ToString();
                    string protocol = Request.IsHttps ? "https://" : "http://";
                    string directory = System.IO.Path.Combine(filesPath, tkt.ControlNumber);
                    string dbPath = $"{filesPath}/{tkt.ControlNumber}";
                    string basePath = System.IO.Path.Combine(filesPath, tkt.ControlNumber);

                    try
                    {
                        if (!Directory.Exists(basePath))
                            Directory.CreateDirectory(basePath);
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, ex);
                        // handle them here
                    }

                    dbFilePath = System.IO.Path.Combine(dbPath, tkt.Evidence.FileName);
                    string filePath = System.IO.Path.Combine(basePath, tkt.Evidence.FileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        tkt.Evidence.CopyTo(fileStream);
                    }
                }

                #region local
                //string filesPath = System.IO.Path.Combine(_appSettings.FilePath, "NgTicketsMedia");
                //string host = Request.Host.ToString();
                //string protocol = Request.IsHttps ? "https://" : "http://";
                //string directory = System.IO.Path.Combine(filesPath, tkt.ControlNumber);
                //string dbPath = $"{filesPath}/{tkt.ControlNumber}";
                //string basePath = System.IO.Path.Combine(filesPath, tkt.ControlNumber);

                //try
                //{
                //    if (!Directory.Exists(basePath))
                //        Directory.CreateDirectory(basePath);
                //}
                //catch (Exception ex)
                //{
                //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                //    // handle them here
                //}

                //string dbFilePath = System.IO.Path.Combine(dbPath, tkt.Evidence.FileName);
                //string filePath = System.IO.Path.Combine(basePath, tkt.Evidence.FileName);

                //using (var fileStream = new FileStream(filePath, FileMode.Create))
                //{
                //    tkt.Evidence.CopyTo(fileStream);
                //}
                #endregion

                #region remote
                //string directory = System.IO.Path.Combine("NgTicketsMedia", tkt.ControlNumber);
                //string dbPath = $"{http.BaseAddress.OriginalString}NgTicketsMedia/{tkt.ControlNumber}";
                //string basePath = Path.Combine("wwwroot", directory);

                //string dbFilePath = dbPath + $"/{tkt.Evidence.FileName}";

                //using var content = new MultipartFormDataContent();
                //var fileContent = new StreamContent(tkt.Evidence.OpenReadStream());
                //fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.Evidence.ContentType);

                //content.Add(content: new StringContent(basePath), name: "dir");
                //content.Add(
                //    content: fileContent,
                //    name: "file",
                //    fileName: tkt.Evidence.FileName
                //);

                //var response = await http.PostAsync("ServerFiles/Save", content);
                //if (!response.IsSuccessStatusCode)
                //{
                //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading evidence file");
                //}

                #endregion

                string contentType = "";
                if (tkt.Evidence.ContentType.StartsWith("image/"))
                {
                    contentType = "img";
                }
                else if (tkt.Evidence.ContentType.StartsWith("video/"))
                {
                    contentType = "vdo";
                }
                entry.Evidence = new ResourceUri { Uri = dbFilePath, type = contentType, Name = tkt.Evidence.FileName };
            }

            string path = "";

            if (_appSettings.Enviroment.IsSuppliersTarget)
                path = Path.Combine("uploads", "NgTickets", tkt.ControlNumber);
            else
            {
                path = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", tkt.ControlNumber);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }

            #region local
            //var path = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", tkt.ControlNumber);
            #endregion

            #region local
            //if (!Directory.Exists(path))
            //{
            //    Directory.CreateDirectory(path);
            //}
            #endregion

            #region remote
            //var path = Path.Combine("uploads", "NgTickets", tkt.ControlNumber );
            #endregion

            if (tkt.File4M != null)
            {
                var uploadResult = new FileUpload();
                string trustedFileNameForStorage = string.Empty;
                var unstrustedFileName = tkt.File4M.FileName;

                trustedFileNameForStorage = Path.GetRandomFileName();

                if (_appSettings.Enviroment.IsSuppliersTarget)
                {
                    using var content = new MultipartFormDataContent();
                    var fileContent = new StreamContent(tkt.File4M.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.File4M.ContentType);

                    content.Add(content: new StringContent(path), name: "dir");
                    content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                    content.Add(
                        content: fileContent,
                        name: "file",
                        fileName: trustedFileNameForStorage
                    );

                    var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                    if (!response.IsSuccessStatusCode)
                    {
                        return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading 4M file");
                    }
                }
                else
                {
                    var finalpath = Path.Combine(path, trustedFileNameForStorage);
                    await using FileStream fs = new(finalpath, FileMode.Create);
                    await tkt.File4M.CopyToAsync(fs);
                }

                #region local
                //var finalpath = Path.Combine(path, trustedFileNameForStorage);
                //await using FileStream fs = new(finalpath, FileMode.Create);
                //await tkt.File4M.CopyToAsync(fs);
                #endregion

                #region remote
                //using var content = new MultipartFormDataContent();
                //var fileContent = new StreamContent(tkt.File4M.OpenReadStream());
                //fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.File4M.ContentType);

                //content.Add(content: new StringContent(path), name: "dir");
                //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                //content.Add(
                //    content: fileContent,
                //    name: "file",
                //    fileName: trustedFileNameForStorage
                //);

                //var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                //if (!response.IsSuccessStatusCode)
                //{
                //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading 4M file");
                //}
                #endregion

                uploadResult.FileName = unstrustedFileName;
                uploadResult.StorageFileName = trustedFileNameForStorage;
                uploadResult.ContentType = tkt.File4M.ContentType;
                uploadResult.UploadDate = DateTime.Now;

                entry.File4M = uploadResult;
            }


            entry.Attachments = new List<FileUpload>();

            if (tkt.Attachments != null)
            {
                foreach (var file in tkt.Attachments)
                {
                    var attachResult = new FileUpload();
                    var trusted = Path.GetRandomFileName();
                    var untrust = file.FileName;

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        using var content = new MultipartFormDataContent();
                        var fileContent = new StreamContent(file.OpenReadStream());
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                        content.Add(content: new StringContent(path), name: "dir");
                        content.Add(content: new StringContent(trusted), name: "trusted");
                        content.Add(
                            content: fileContent,
                            name: "file",
                            fileName: file.FileName
                        );

                        var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                        if (!response.IsSuccessStatusCode)
                        {
                            return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {tkt.File4M.FileName}");
                        }
                    }
                    else
                    {
                        var target = Path.Combine(path, trusted);
                        await using FileStream stream = new(target, FileMode.Create);
                        await file.CopyToAsync(stream);
                    }

                    #region local
                    //var target = Path.Combine(path, trusted);
                    //await using FileStream stream = new(target, FileMode.Create);
                    //await file.CopyToAsync(stream);
                    #endregion

                    #region remote
                    //using var content = new MultipartFormDataContent();
                    //var fileContent = new StreamContent(file.OpenReadStream());
                    //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    //content.Add(content: new StringContent(path), name: "dir");
                    //content.Add(content: new StringContent(trusted), name: "trusted");
                    //content.Add(
                    //    content: fileContent,
                    //    name: "file",
                    //    fileName: file.FileName
                    //);

                    //var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                    //if (!response.IsSuccessStatusCode)
                    //{
                    //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {tkt.File4M.FileName}");
                    //}
                    #endregion

                    attachResult.FileName = untrust;
                    attachResult.StorageFileName = trusted;
                    attachResult.ContentType = file.ContentType;
                    attachResult.UploadDate = DateTime.Now;

                    entry.Attachments.Add(attachResult);
                }
            }

            _context.NGTickets.Add(entry);

            await _context.SaveChangesAsync();

            return Ok();
        }



        [HttpPut]
        public async Task<IActionResult> Edit([FromForm]NgTktPostDto tkt)
        {
            var entry = await _context.NGTickets.Include(p=>p.To).Include(p=>p.File4M).Include(p=>p.Evidence).Include(p=>p.Attachments)
                .FirstOrDefaultAsync(p => p.TicketID == tkt.TicketID);
            if (ModelState.IsValid)
            {
                try
                {
                    //Works for both local and remote
                    var oldPath = entry.ControlNumber;

                    string year = DateTime.Today.ToString("yy");
                    string consecutive = "";
                    string LastCN = "";
                    int LastCNInt = 0;

                    NGTicket ticketExample = await _context.NGTickets.FirstOrDefaultAsync(t => t.TicketID == tkt.TicketID);

                    if (ticketExample.Status == 0 && tkt.Status != 0)
                    {
                        if (_context.NGTickets.Where(p => p.Status != 0 && p.IsActive == true && p.ControlNumber != null && p.ControlNumber.Substring(2, 2).Contains(year)).Count() != 0)
                        {
                            LastCN = LastCN + _context.NGTickets.Where(p => p.ControlNumber.Length > 6 && p.ControlNumber.Substring(2, 2).Contains(year) && p.Status != 0 && p.IsActive==true).OrderBy(p => p.ControlNumber.Substring(7, 4)).Last().ControlNumber;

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
                    }

                    tkt.ControlNumber = tkt.ControlNumber.Split("_")[0] + consecutive;

                    entry.Status = tkt.Status;
                    entry.ControlNumber = tkt.ControlNumber;
                    entry.Part = tkt.Part;
                    entry.Model = tkt.Model;
                    entry.JudgeDate = tkt.JudgeDate;
                    entry.MadeBy = tkt.MadeBy != null ? await _context.Users.FirstOrDefaultAsync(p => p.UserID == tkt.MadeBy) : null;
                    entry.Staff = tkt.Staff != null ? await _context.Users.FirstOrDefaultAsync(p => p.UserID == tkt.Staff) : null;
                    entry.Lider = tkt.Lider != null ? await _context.Users.FirstOrDefaultAsync(p => p.UserID == tkt.Lider) : null;
                    entry.To = tkt.To != null ? await _context.Users.Where(p => tkt.To.Contains(p.UserID)).ToListAsync() : null;


                    if (tkt.Evidence != null)
                    {
                        string dbFilePath = "";
                        string basePath = "";

                        if (_appSettings.Enviroment.IsSuppliersTarget)
                        {
                            string oldDir = Path.Combine("wwwroot", "NgTicketsMedia", oldPath);
                            string directory = System.IO.Path.Combine("NgTicketsMedia", tkt.Part + tkt.JudgeDate.Value.ToString("'_'yyyyMMdd'_'HHmm"));
                            string dbPath = $"{http.BaseAddress.OriginalString}NgTicketsMedia/{tkt.Part + tkt.JudgeDate.Value.ToString("'_'yyyyMMdd'_'HHmm")}";
                            basePath = Path.Combine("wwwroot", directory);

                            dbFilePath = dbPath + $"/{tkt.Evidence.FileName}";

                            var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={oldDir}");
                            var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                            if (!string.IsNullOrEmpty(oldPath) || boolean)
                            {
                                if (oldDir != basePath)
                                    await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldDir}&&newdir={basePath}");
                            }

                            using var content = new MultipartFormDataContent();
                            var fileContent = new StreamContent(tkt.Evidence.OpenReadStream());
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.Evidence.ContentType);

                            content.Add(content: new StringContent(basePath), name: "dir");
                            content.Add(
                                content: fileContent,
                                name: "file",
                                fileName: tkt.Evidence.FileName
                            );

                            response = await http.PostAsync("ServerFiles/Save", content);
                            if (!response.IsSuccessStatusCode)
                            {
                                return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading evidence file");
                            }
                        }
                        else
                        {
                            string oldDir = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", oldPath);
                            string host = Request.Host.ToString();
                            string protocol = Request.IsHttps ? "https://" : "http://";
                            string directory = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);
                            string dbPath = $"{_appSettings.FilePath}/NgTicketsMedia/{tkt.ControlNumber}";
                            basePath = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);

                            try
                            {
                                if (string.IsNullOrEmpty(oldPath) || !Directory.Exists(oldDir))
                                {
                                    if (!Directory.Exists(basePath))
                                        Directory.CreateDirectory(basePath);
                                }
                                else
                                {
                                    if (oldDir != basePath)
                                        Directory.Move(oldDir, basePath);
                                }

                            }
                            catch (Exception ex)
                            {
                                return StatusCode(StatusCodes.Status500InternalServerError, ex);
                                // handle them here
                            }

                            dbFilePath = System.IO.Path.Combine(dbPath, tkt.Evidence.FileName);
                            string filePath = System.IO.Path.Combine(basePath, tkt.Evidence.FileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                tkt.Evidence.CopyTo(fileStream);
                            }
                        }

                        #region local
                        //string oldDir = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", oldPath);
                        //string host = Request.Host.ToString();
                        //string protocol = Request.IsHttps ? "https://" : "http://";
                        //string directory = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);
                        //string dbPath = $"{_appSettings.FilePath}/NgTicketsMedia/{tkt.ControlNumber}";
                        //string basePath = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);

                        //try
                        //{
                        //    if (string.IsNullOrEmpty(oldPath) || !Directory.Exists(oldDir))
                        //    {
                        //        if (!Directory.Exists(basePath))
                        //            Directory.CreateDirectory(basePath);
                        //    }
                        //    else
                        //    {
                        //        if (oldDir != basePath)
                        //            Directory.Move(oldDir, basePath);
                        //    }

                        //}
                        //catch (Exception ex)
                        //{
                        //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                        //    // handle them here
                        //}
                        #endregion

                        #region remote
                        //string oldDir = Path.Combine("wwwroot", "NgTicketsMedia", oldPath);
                        //string directory = System.IO.Path.Combine("NgTicketsMedia", tkt.Part + tkt.JudgeDate.Value.ToString("'_'yyyyMMdd'_'HHmm"));
                        //string dbPath = $"{http.BaseAddress.OriginalString}NgTicketsMedia/{tkt.Part + tkt.JudgeDate.Value.ToString("'_'yyyyMMdd'_'HHmm")}";
                        //string basePath = Path.Combine("wwwroot", directory);

                        //string dbFilePath = dbPath + $"/{tkt.Evidence.FileName}";

                        //var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={oldDir}");
                        //var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                        //if (!string.IsNullOrEmpty(oldPath) || boolean)
                        //{
                        //    if (oldDir != basePath)
                        //        await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldDir}&&newdir={basePath}");
                        //}

                        //using var content = new MultipartFormDataContent();
                        //var fileContent = new StreamContent(tkt.Evidence.OpenReadStream());
                        //fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.Evidence.ContentType);

                        //content.Add(content: new StringContent(basePath), name: "dir");
                        //content.Add(
                        //    content: fileContent,
                        //    name: "file",
                        //    fileName: tkt.Evidence.FileName
                        //);

                        //response = await http.PostAsync("ServerFiles/Save", content);
                        //if (!response.IsSuccessStatusCode)
                        //{
                        //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem uploading evidence file");
                        //}

                        #endregion


                        #region local
                        //string dbFilePath = System.IO.Path.Combine(dbPath, tkt.Evidence.FileName);
                        //string filePath = System.IO.Path.Combine(basePath, tkt.Evidence.FileName);

                        //using (var fileStream = new FileStream(filePath, FileMode.Create))
                        //{
                        //    tkt.Evidence.CopyTo(fileStream);
                        //}
                        #endregion

                        string contentType = "";
                        if (tkt.Evidence.ContentType.StartsWith("image/"))
                        {
                            contentType = "img";
                        }
                        else if (tkt.Evidence.ContentType.StartsWith("video/"))
                        {
                            contentType = "vdo";
                        }
                        if (entry.Evidence != null && tkt.RemEvid)
                        {
                            if(_appSettings.Enviroment.IsSuppliersTarget)
                                await http.GetAsync($"ServerFiles/DeleteFile?dir={basePath}&&name={entry.Evidence.Name}");
                            else
                            {
                                string FFpath = Path.Combine(basePath, entry.Evidence.Name);
                                if (System.IO.File.Exists(FFpath))
                                {
                                    System.IO.File.Delete(FFpath);
                                }
                            }

                            #region local
                            //string FFpath = Path.Combine(basePath, entry.Evidence.Name);
                            //if (System.IO.File.Exists(FFpath))
                            //{
                            //    System.IO.File.Delete(FFpath);
                            //}
                            #endregion
                            #region remote
                            //await http.GetAsync($"ServerFiles/DeleteFile?dir={basePath}&&name={entry.Evidence.Name}");
                            #endregion
                            _context.Remove(entry.Evidence);
                        }
                        entry.Evidence = new ResourceUri { Uri = dbFilePath, type = contentType, Name = tkt.Evidence.FileName };
                    }
                    else if (oldPath.Contains("Draft") && tkt.Status!=0)
                    {
                        string dbFilePath = "";

                        if (_appSettings.Enviroment.IsSuppliersTarget)
                        {
                            string oldDir = Path.Combine("wwwroot", "NgTicketsMedia", oldPath);
                            string directory = System.IO.Path.Combine("NgTicketsMedia", tkt.ControlNumber);
                            string dbPath = $"{http.BaseAddress.OriginalString}NgTicketsMedia/{tkt.ControlNumber}";
                            string basePath = Path.Combine("wwwroot", directory);

                            dbFilePath = dbPath + $"/{tkt.Evidence.FileName}";

                            var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={oldDir}");
                            var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                            if (!string.IsNullOrEmpty(oldPath) || boolean)
                            {
                                if (oldDir != basePath)
                                    await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldDir}&&newdir={basePath}");
                            }
                        }
                        else
                        {
                            string oldDir = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", oldPath);
                            string host = Request.Host.ToString();
                            string protocol = Request.IsHttps ? "https" : "http";
                            string directory = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);
                            string dbPath = $"{_appSettings.FilePath}/NgTicketsMedia/{tkt.ControlNumber}";
                            string basePath = System.IO.Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);
                            try
                            {
                                if (oldDir != basePath)
                                    Directory.Move(oldDir, basePath);
                            }
                            catch (Exception ex)
                            {
                                return StatusCode(StatusCodes.Status500InternalServerError, ex);
                                // handle them here
                            }

                            dbFilePath = System.IO.Path.Combine(dbPath, entry.Evidence.Name);
                        }

                        #region local
                        //string oldDir = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", oldPath);
                        //string host = Request.Host.ToString();
                        //string protocol = Request.IsHttps ? "https" : "http";
                        //string directory = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);
                        //string dbPath = $"{_appSettings.FilePath}/NgTicketsMedia/{tkt.ControlNumber}";
                        //string basePath = System.IO.Path.Combine(_appSettings.FilePath, "NgTicketsMedia", tkt.ControlNumber);
                        //try
                        //{
                        //    if (oldDir != basePath)
                        //        Directory.Move(oldDir, basePath);
                        //}
                        //catch (Exception ex)
                        //{
                        //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                        //    // handle them here
                        //}

                        //string dbFilePath = System.IO.Path.Combine(dbPath, entry.Evidence.Name);

                        #endregion

                        #region remote
                        //string oldDir = Path.Combine("wwwroot", "NgTicketsMedia", oldPath);
                        //string directory = System.IO.Path.Combine("NgTicketsMedia", tkt.ControlNumber);
                        //string dbPath = $"{http.BaseAddress.OriginalString}NgTicketsMedia/{tkt.ControlNumber}";
                        //string basePath = Path.Combine("wwwroot", directory);

                        //string dbFilePath = dbPath + $"/{tkt.Evidence.FileName}";

                        //var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={oldDir}");
                        //var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                        //if (!string.IsNullOrEmpty(oldPath) || boolean)
                        //{
                        //    if (oldDir != basePath)
                        //        await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldDir}&&newdir={basePath}");
                        //}

                        #endregion

                        entry.Evidence.Uri = dbFilePath;
                    }

                    string prevPath = "";
                    string path = "";

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        prevPath = Path.Combine("uploads", "NgTickets", oldPath);
                        path = Path.Combine("uploads", "NgTickets", tkt.ControlNumber);
                    }
                    else
                    {
                        prevPath = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", oldPath);
                        path = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", tkt.ControlNumber);
                        try
                        {
                            if (string.IsNullOrEmpty(oldPath) || !Directory.Exists(prevPath))
                            {
                                if (!Directory.Exists(path))
                                    Directory.CreateDirectory(path);
                            }
                            else
                            {
                                if (tkt.ControlNumber != oldPath)
                                    Directory.Move(prevPath, path);
                            }

                        }
                        catch (Exception ex)
                        {
                            return StatusCode(StatusCodes.Status500InternalServerError, ex);
                            // handle them here
                        }
                    }

                    #region local
                    //var prevPath = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", oldPath);
                    //var path = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", tkt.ControlNumber);
                    #endregion
                    #region local
                    //try
                    //{
                    //    if (string.IsNullOrEmpty(oldPath) || !Directory.Exists(prevPath))
                    //    {
                    //        if (!Directory.Exists(path))
                    //            Directory.CreateDirectory(path);
                    //    }
                    //    else
                    //    {
                    //        if (tkt.ControlNumber != oldPath)
                    //            Directory.Move(prevPath, path);
                    //    }

                    //}
                    //catch (Exception ex)
                    //{
                    //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                    //    // handle them here
                    //}
                    #endregion

                    #region remote
                    //var prevPath = Path.Combine("uploads", "NgTickets", oldPath);
                    //var path = Path.Combine("uploads", "NgTickets", tkt.ControlNumber);
                    #endregion

                    if (tkt.File4M != null)
                    {
                        var uploadResult = new FileUpload();
                        string trustedFileNameForStorage = string.Empty;
                        var unstrustedFileName = tkt.File4M.FileName;

                        trustedFileNameForStorage = Path.GetRandomFileName();

                        HttpResponseMessage response = null;

                        if (_appSettings.Enviroment.IsSuppliersTarget)
                        {
                            response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={prevPath}");
                            var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                            if (!string.IsNullOrEmpty(oldPath) || boolean)
                            {
                                if (tkt.ControlNumber != oldPath)
                                    await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldPath}&&newdir={path}");
                            }
                        }

                        #region remote
                        //var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={prevPath}");
                        //var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                        //if (!string.IsNullOrEmpty(oldPath) || boolean)
                        //{
                        //    if (tkt.ControlNumber != oldPath)
                        //        await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldPath}&&newdir={path}");
                        //}
                        #endregion

                        if (entry.File4M != null && tkt.RemF4M)
                        {
                            if (_appSettings.Enviroment.IsSuppliersTarget)
                                await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={entry.File4M.StorageFileName}");
                            else
                            {
                                string FFpath = Path.Combine(path, entry.File4M.StorageFileName);
                                if (System.IO.File.Exists(FFpath))
                                {
                                    System.IO.File.Delete(FFpath);
                                }
                            }

                            #region local
                            //string FFpath = Path.Combine(path, entry.File4M.StorageFileName);
                            //if (System.IO.File.Exists(FFpath))
                            //{
                            //    System.IO.File.Delete(FFpath);
                            //}
                            #endregion
                            #region remote
                            //await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={entry.File4M.StorageFileName}");
                            #endregion
                            _context.Remove(entry.File4M);
                        }

                        if (_appSettings.Enviroment.IsSuppliersTarget)
                        {
                            using var content = new MultipartFormDataContent();
                            var fileContent = new StreamContent(tkt.File4M.OpenReadStream());
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.File4M.ContentType);

                            content.Add(content: new StringContent(path), name: "dir");
                            content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                            content.Add(
                                content: fileContent,
                                name: "file",
                                fileName: tkt.File4M.FileName
                            );

                            response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                            if (!response.IsSuccessStatusCode)
                            {
                                return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {tkt.File4M.FileName}");
                            }
                        }
                        else
                        {
                            var finalpath = Path.Combine(path, trustedFileNameForStorage);
                            await using FileStream fs = new(finalpath, FileMode.Create);
                            await tkt.File4M.CopyToAsync(fs);
                        }

                        #region local
                        //var finalpath = Path.Combine(path, trustedFileNameForStorage);
                        //await using FileStream fs = new(finalpath, FileMode.Create);
                        //await tkt.File4M.CopyToAsync(fs);
                        #endregion

                        #region remote
                        //using var content = new MultipartFormDataContent();
                        //var fileContent = new StreamContent(tkt.File4M.OpenReadStream());
                        //fileContent.Headers.ContentType = new MediaTypeHeaderValue(tkt.File4M.ContentType);

                        //content.Add(content: new StringContent(path), name: "dir");
                        //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
                        //content.Add(
                        //    content: fileContent,
                        //    name: "file",
                        //    fileName: tkt.File4M.FileName
                        //);

                        //response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                        //if (!response.IsSuccessStatusCode)
                        //{
                        //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {tkt.File4M.FileName}");
                        //}
                        #endregion

                        uploadResult.FileName = unstrustedFileName;
                        uploadResult.StorageFileName = trustedFileNameForStorage;
                        uploadResult.ContentType = tkt.File4M.ContentType;
                        uploadResult.UploadDate = DateTime.Now;

                        entry.File4M = uploadResult;
                    }
                    else if (oldPath.Contains("Draft") && tkt.Status != 0)
                    {
                        if (_appSettings.Enviroment.IsSuppliersTarget)
                        {
                            var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={prevPath}");
                            var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                            if (!string.IsNullOrEmpty(oldPath) || boolean)
                            {
                                if (tkt.ControlNumber != oldPath)
                                    await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldPath}&&newdir={path}");
                            }
                        }
                        else
                        {
                            try
                            {
                                if (string.IsNullOrEmpty(oldPath) || !Directory.Exists(prevPath))
                                {
                                    if (!Directory.Exists(path))
                                        Directory.CreateDirectory(path);
                                }
                                else
                                {
                                    if (tkt.ControlNumber != oldPath)
                                        Directory.Move(prevPath, path);
                                }

                            }
                            catch (Exception ex)
                            {
                                return StatusCode(StatusCodes.Status500InternalServerError, ex);
                                // handle them here
                            }
                        }

                        #region local
                        //try
                        //{
                        //    if (string.IsNullOrEmpty(oldPath) || !Directory.Exists(prevPath))
                        //    {
                        //        if (!Directory.Exists(path))
                        //            Directory.CreateDirectory(path);
                        //    }
                        //    else
                        //    {
                        //        if (tkt.ControlNumber != oldPath)
                        //            Directory.Move(prevPath, path);
                        //    }

                        //}
                        //catch (Exception ex)
                        //{
                        //    return StatusCode(StatusCodes.Status500InternalServerError, ex);
                        //    // handle them here
                        //}
                        #endregion

                        #region remote
                        //var response = await http.GetAsync($"ServerFiles/DirectoryExist?dir={prevPath}");
                        //var boolean = JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync());

                        //if (!string.IsNullOrEmpty(oldPath) || boolean)
                        //{
                        //    if (tkt.ControlNumber != oldPath)
                        //        await http.GetAsync($"ServerFiles/RenameDirectory?dir={oldPath}&&newdir={path}");
                        //}
                        #endregion
                    }


                    entry.Attachments ??= new List<FileUpload>();

                    //if(tkt.RemAttch != null)
                    //{
                    //    foreach (var olds in tkt.RemAttch)
                    //    {
                    //        var toremove = entry.Attachments.FirstOrDefault(p => p.FileUploadId == olds);

                    //        string FFpath = Path.Combine(path, entry.File4M.StorageFileName);
                    //        if (System.IO.File.Exists(FFpath))
                    //        {
                    //            System.IO.File.Delete(FFpath);
                    //        }

                    //        entry.Attachments.Remove(toremove);
                    //        _context.Remove(toremove);
                    //    }
                    //}

                    if (tkt.Attachments != null)
                    {
                        foreach (var file in tkt.Attachments)
                        {
                            var attachResult = new FileUpload();
                            var trusted = Path.GetRandomFileName();
                            var untrust = file.FileName;

                            if (_appSettings.Enviroment.IsSuppliersTarget)
                            {
                                using var content = new MultipartFormDataContent();
                                var fileContent = new StreamContent(file.OpenReadStream());
                                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                                content.Add(content: new StringContent(path), name: "dir");
                                content.Add(content: new StringContent(trusted), name: "trusted");
                                content.Add(
                                    content: fileContent,
                                    name: "file",
                                    fileName: file.FileName
                                );

                                var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                                if (!response.IsSuccessStatusCode)
                                {
                                    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {file.FileName}");
                                }
                            }
                            else
                            {
                                var target = Path.Combine(path, trusted);

                                await using FileStream stream = new(target, FileMode.Create);
                                await file.CopyToAsync(stream);
                            }

                            #region local
                            //var target = Path.Combine(path, trusted);

                            //await using FileStream stream = new(target, FileMode.Create);
                            //await file.CopyToAsync(stream);
                            #endregion

                            #region remote
                            //using var content = new MultipartFormDataContent();
                            //var fileContent = new StreamContent(file.OpenReadStream());
                            //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                            //content.Add(content: new StringContent(path), name: "dir");
                            //content.Add(content: new StringContent(trusted), name: "trusted");
                            //content.Add(
                            //    content: fileContent,
                            //    name: "file",
                            //    fileName: file.FileName
                            //);

                            //var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                            //if (!response.IsSuccessStatusCode)
                            //{
                            //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {file.FileName}");
                            //}
                            #endregion

                            attachResult.FileName = untrust;
                            attachResult.StorageFileName = trusted;
                            attachResult.ContentType = file.ContentType;
                            attachResult.UploadDate = DateTime.Now;

                            entry.Attachments.Add(attachResult);
                        }
                    }

                    _context.Update(entry);

                    await _context.SaveChangesAsync();

                    return Ok();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NGTicketExists(tkt.TicketID.GetValueOrDefault()))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                //return RedirectToAction(nameof(Index));
            }
            return Ok(tkt);
        }

        [HttpPatch("Status")]
        public async Task<ActionResult> UpdateStatus([FromForm]NgTktJudgementDto tkt)
        {
            var entry = await _context.NGTickets
                .FirstOrDefaultAsync(p => p.TicketID == tkt.TicketId);
            if (ModelState.IsValid)
            {
                try
                {
                    entry.Status = tkt.Status;
                    entry.Judgement = tkt.Judgement ?? entry.Judgement;

                    switch (entry.Status)
                    {
                        case 1:
                            entry.Reason = tkt.Message;

                            entry.RejectionEvidence ??= new List<FileUpload>();

                            string prevPath = "";

                            if (_appSettings.Enviroment.IsSuppliersTarget)
                                prevPath = Path.Combine("uploads", "NgTickets", entry.ControlNumber);
                            else
                                prevPath = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", entry.ControlNumber);

                            #region local
                            //var prevPath = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", entry.ControlNumber);
                            #endregion

                            #region remote
                            //var prevPath = Path.Combine("uploads", "NgTickets", entry.ControlNumber);
                            #endregion

                            if (tkt.RejectEv != null)
                            {
                                foreach (var file in tkt.RejectEv)
                                {
                                    var attachResult = new FileUpload();
                                    var trusted = Path.GetRandomFileName();
                                    var untrust = file.FileName;

                                    if (_appSettings.Enviroment.IsSuppliersTarget)
                                    {
                                        using var content = new MultipartFormDataContent();
                                        var fileContent = new StreamContent(file.OpenReadStream());
                                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                                        content.Add(content: new StringContent(prevPath), name: "dir");
                                        content.Add(content: new StringContent(trusted), name: "trusted");
                                        content.Add(
                                            content: fileContent,
                                            name: "file",
                                            fileName: file.FileName
                                        );

                                        var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                                        if (!response.IsSuccessStatusCode)
                                        {
                                            return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {file.FileName}");
                                        }
                                    }
                                    else
                                    {
                                        if (!Directory.Exists(prevPath))
                                            Directory.CreateDirectory(prevPath);

                                        var target = Path.Combine(prevPath, trusted);

                                        await using FileStream stream = new(target, FileMode.Create);
                                        await file.CopyToAsync(stream);
                                    }

                                    #region local
                                    //if (!Directory.Exists(prevPath))
                                    //    Directory.CreateDirectory(prevPath);

                                    //var target = Path.Combine(prevPath, trusted);

                                    //await using FileStream stream = new(target, FileMode.Create);
                                    //await file.CopyToAsync(stream);
                                    #endregion

                                    #region remote
                                    //using var content = new MultipartFormDataContent();
                                    //var fileContent = new StreamContent(file.OpenReadStream());
                                    //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                                    //content.Add(content: new StringContent(prevPath), name: "dir");
                                    //content.Add(content: new StringContent(trusted), name: "trusted");
                                    //content.Add(
                                    //    content: fileContent,
                                    //    name: "file",
                                    //    fileName: file.FileName
                                    //);

                                    //var response = await http.PostAsync("ServerFiles/SaveTrusted", content);
                                    //if (!response.IsSuccessStatusCode)
                                    //{
                                    //    return StatusCode(((int)HttpStatusCode.InternalServerError), $"Problem uploading attachment file {file.FileName}");
                                    //}
                                    #endregion

                                    attachResult.FileName = untrust;
                                    attachResult.StorageFileName = trusted;
                                    attachResult.ContentType = file.ContentType;
                                    attachResult.UploadDate = DateTime.Now;

                                    entry.RejectionEvidence.Add(attachResult);
                                }
                            }

                            break;
                        case 2:
                            entry.MovePartsDate = tkt.MovePartsDate;
                            break;
                    }

                    _context.Update(entry);

                    await _context.SaveChangesAsync();

                    return Ok();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NGTicketExists(tkt.TicketId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                //return RedirectToAction(nameof(Index));
            }
            return Ok(tkt);
        }

        [HttpPatch]
        public async Task<ActionResult> DeleteFile(int tid, int sfid)
        {
            var ttd = await _context.NGTickets.Include(p => p.Attachments).FirstOrDefaultAsync(p => p.TicketID == tid);

            var SF = ttd.Attachments.FirstOrDefault(p => p.FileUploadId == sfid);

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                var path = $"uploads\\NgTickets\\{ttd.ControlNumber}";
                await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={SF.StorageFileName}");
            }
            else
            {
                var path = Path.Combine(_appSettings.FilePath, $"uploads\\NgTickets\\{ttd.ControlNumber}");

                var FFpath = Path.Combine(path, SF.StorageFileName);
                if (Directory.Exists(path))
                {

                    if (System.IO.File.Exists(FFpath))
                    {
                        System.IO.File.Delete(FFpath);
                    }
                    if (Directory.GetFiles(path).Length == 0)
                        Directory.Delete(path);
                }
            }

            #region local
            //var path = Path.Combine(_appSettings.FilePath, $"uploads\\NgTickets\\{ttd.ControlNumber}");
            #endregion

            #region remote
            //var path = $"uploads\\NgTickets\\{ttd.ControlNumber}";
            #endregion

            #region local
            //var FFpath = Path.Combine(path, SF.StorageFileName);
            //if (Directory.Exists(path))
            //{

            //    if (System.IO.File.Exists(FFpath))
            //    {
            //        System.IO.File.Delete(FFpath);
            //    }
            //    if (Directory.GetFiles(path).Length == 0)
            //        Directory.Delete(path);
            //}
            #endregion

            #region remote
            //await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={SF.StorageFileName}");
            #endregion

            ttd.Attachments.Remove(SF);
            _context.FileUpload.Remove(SF);

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var ps = await _context.NGTickets.FirstOrDefaultAsync(p => p.TicketID == id);

            ps.IsActive = false;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var ps = await _context.NGTickets.Include(p => p.To).Include(p => p.File4M).Include(p => p.Evidence).Include(p => p.Attachments)
                .FirstOrDefaultAsync(p => p.TicketID == id);

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                var evidence = Path.Combine("wwwroot", "NgTicketsMedia", ps.ControlNumber);
                var response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={evidence}");
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
                }
                var basePath = Path.Combine("uploads", "NgTickets", ps.ControlNumber);
                response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={basePath}");
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
                }
            }
            else
            {
                var evidence = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", ps.ControlNumber);
                if (Directory.Exists(evidence))
                {
                    var files = Directory.GetFiles(evidence);
                    foreach (var file in files)
                    {
                        if (System.IO.File.Exists(file))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                    Directory.Delete(evidence);
                }

                var basePath = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", ps.ControlNumber);
                if (Directory.Exists(basePath))
                {
                    var files = Directory.GetFiles(basePath);
                    foreach (var file in files)
                    {
                        if (System.IO.File.Exists(file))
                        {
                            System.IO.File.Delete(file);
                        }
                    }
                    Directory.Delete(basePath);
                }
            }

            #region local
            //var evidence = Path.Combine(_appSettings.FilePath, "NgTicketsMedia", ps.ControlNumber);
            //if (Directory.Exists(evidence))
            //{
            //    var files = Directory.GetFiles(evidence);
            //    foreach (var file in files)
            //    {
            //        if (System.IO.File.Exists(file))
            //        {
            //            System.IO.File.Delete(file);
            //        }
            //    }
            //    Directory.Delete(evidence);
            //}

            //var basePath = Path.Combine(_appSettings.FilePath, "uploads", "NgTickets", ps.ControlNumber);
            //if (Directory.Exists(basePath))
            //{
            //    var files = Directory.GetFiles(basePath);
            //    foreach (var file in files)
            //    {
            //        if (System.IO.File.Exists(file))
            //        {
            //            System.IO.File.Delete(file);
            //        }
            //    }
            //    Directory.Delete(basePath);
            //}
            #endregion

            #region remote
            //var evidence = Path.Combine("wwwroot", "NgTicketsMedia", ps.ControlNumber);
            //var response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={evidence}");
            //if (!response.IsSuccessStatusCode)
            //{
            //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
            //}
            //var basePath = Path.Combine("uploads", "NgTickets", ps.ControlNumber);
            //response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={basePath}");
            //if (!response.IsSuccessStatusCode)
            //{
            //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
            //}
            #endregion

            _context.Remove(ps.Evidence);
            _context.Remove(ps.File4M);

            foreach (var rscrs in ps.Attachments)
            {
                _context.Remove(rscrs);
            }

            _context.Remove(ps);
            await _context.SaveChangesAsync();

            return Ok();
        }

        private bool NGTicketExists(int id)
        {
          return (_context.NGTickets?.Any(e => e.TicketID == id)).GetValueOrDefault();
        }

        protected static Expression<Func<T, object>>? BuildKeySelector<T>(string label)
        {
            var paramExp = Expression.Parameter(typeof(T));

            MemberExpression? propExp;
            MemberExpression? innerPropExp;
            UnaryExpression? convertedExp;
            Expression<Func<T, object>>? keySelectorExp = null;

            switch (label)
            {
                case "cn_field":
                    propExp = Expression.PropertyOrField(paramExp, "ControlNumber");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "pn_field":
                    propExp = Expression.PropertyOrField(paramExp, "Part");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "md_field":

                    propExp = Expression.PropertyOrField(paramExp, "Model");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "jt_field":
                    propExp = Expression.PropertyOrField(paramExp, "Judgement");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "st_field":
                    propExp = Expression.PropertyOrField(paramExp, "Status");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                default:
                    propExp = Expression.PropertyOrField(paramExp, "TicketID");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
            }
            return keySelectorExp;
        }
    }

    public class NGtktPaginationDto
    {
        public List<NgTktDto> Tickets { get; set; }
        public int TotalCount { get; set; }
    }

    public class NgTktJudgementDto
    {
        public int TicketId { get; set; }
        public string? Message { get; set; }
        public int Status { get; set; }
        public int? Judgement { get; set; }
        public DateTime? MovePartsDate { get; set; }
        public List<IFormFile>? RejectEv { get; set; }
    }
}
