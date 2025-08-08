using AutoMapper;
using Azure;
using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using static System.Net.WebRequestMethods;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PartStatusController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IWebHostEnvironment _env;
        private readonly AppSettings _appSettings;
        private readonly HttpClient http;

        public PartStatusController(DatabaseContext context, IWebHostEnvironment environment, IOptions<AppSettings> appSettings)
        {
            this.context = context;
            _env = environment;
            _appSettings = appSettings.Value;

            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            http = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://10.91.49.59:10204/"),
                //BaseAddress = new Uri("https://localhost:7226/"),
            };
        }

        [HttpGet("all/{pirId}", Name = "getPrtSts")]
        public async Task<ActionResult<List<PrtStsRespDto>>> Get(int pirId)
        {
            var ps = await context.PartStatuses.Include(p=>p.Files).Where(p=>p.Pir.PIRID == pirId && p.IsActive).Select(s=>new PrtStsRespDto
            {
                StatusID = s.StatusID,
                Pir = new PirPrtStsResp { PIRID = s.Pir.PIRID, ControlNumber = s.Pir.ControlNumber, ScrapAt = s.Pir.ScrapAt },
                Responsible = s.Responsible != null ?
                    new UsrPrtStsResp { UserID = s.Responsible.UserID, DisplayName = s.Responsible.DisplayName } : null,
                Date = s.Date,
                StatusStep = s.StatusStep,
                Files = s.Files
            }).ToListAsync();

            return ps;
        }

        [HttpGet("{sId}", Name = "getSinglePrtSts")]
        public async Task<ActionResult<PartStatus?>> GetById(int sId)
        {
            return await context.PartStatuses.
                Include(p=>p.Files).
                Select(s=> new PartStatus() { 
                    StatusID = s.StatusID,
                    StatusStep = s.StatusStep,
                    Date = s.Date,
                    Location = s.Location,
                    Files = s.Files,
                    Pir = new PIR() { Parts = s.Pir.Parts },
                    Responsible = s.Responsible != null ? new Users() { UserID = s.Responsible.UserID, DisplayName = s.Responsible.DisplayName } : null
                }).
                FirstOrDefaultAsync(p => p.StatusID == sId);
        }

        [HttpGet("Latest/{pirId}", Name = "getLatest")]
        public async Task<ActionResult<PartStatus?>> GetLatest(int pirId)
        {
            var pir = await context.PIR.Include(p => p.Parts).ThenInclude(p => p.PartInfo).AsNoTracking().FirstOrDefaultAsync(p => p.PIRID == pirId);

            var latest = await context.PartStatuses.
                Include(p => p.Files).
                Where(p=>p.Pir.PIRID == pirId).
                Select(s => new PartStatus()
                {
                    StatusID = s.StatusID,
                    StatusStep = s.StatusStep,
                    Date = s.Date,
                    Location = s.Location,
                    Files = s.Files,
                    Pir = new PIR() { PIRID = s.Pir.PIRID, Judgement = s.Pir.Judgement, ScrapAt = s.Pir.ScrapAt },
                    Responsible = s.Responsible != null ? new Users() { UserID = s.Responsible.UserID, DisplayName = s.Responsible.DisplayName } : null
                }).
                OrderBy(p=>p.Date).
                LastOrDefaultAsync();

            foreach(var p in pir.Parts)
            {
                var part = new ReviewedParts()
                {
                    PartInfo = new PartMaster() { PartID = p.PartInfo.PartID, PartNumber = p.PartInfo.PartNumber, PartDescription = p.PartInfo.PartDescription },
                    PDSN_RAN_VIN_TRIM = p.PDSN_RAN_VIN_TRIM,
                    Tally = p.Tally,
                    Order = p.Order,
                    ReviewdPartID = p.ReviewdPartID
                };
                latest.Pir.Parts.Add(part);
            }

            return latest;

        }

        [HttpPost]
        public async Task<ActionResult> Create([FromForm]PrtStsDto status)
        {
            var PtStatus = new PartStatus()
            {
                Pir = await context.PIR.FirstOrDefaultAsync(p=>p.PIRID == status.Pir),
                Responsible = await context.Users.FirstOrDefaultAsync(p=>p.UserID == status.Responsible),
                StatusStep = status.StatusStep,
                Date = status.Date,
                Files = new List<FileUpload>()
            };

            string path = string.Empty;

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                path = $"uploads\\PSFiles\\{status.CtrlNmbr}";
            }
            else
            {
                path = Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{status.CtrlNmbr}");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
            }

                #region remote
                //var path = $"uploads\\PSFiles\\{status.CtrlNmbr}";
                #endregion

                #region local
                //var path = Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{status.CtrlNmbr}");
                //if (!Directory.Exists(path))
                //{
                //    Directory.CreateDirectory(path);
                //}
            #endregion

            if (status.Files != null)
            {
                foreach (var file in status.Files)
                {
                    var uploadResult = new FileUpload();
                    string trustedFileNameForStorage = string.Empty;
                    var unstrustedFileName = file.FileName;

                    trustedFileNameForStorage = Path.GetRandomFileName();

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        using var content = new MultipartFormDataContent();
                        var fileContent = new StreamContent(file.OpenReadStream());
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                        content.Add(content: new StringContent(path), name: "dir");
                        content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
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
                        var finalpath = Path.Combine(path, trustedFileNameForStorage);

                        await using FileStream fs = new(finalpath, FileMode.Create);
                        await file.CopyToAsync(fs);
                    }

                    #region local
                    //var finalpath = Path.Combine(path, trustedFileNameForStorage);

                    //await using FileStream fs = new(finalpath, FileMode.Create);
                    //await file.CopyToAsync(fs);
                    #endregion

                    #region remote
                    //using var content = new MultipartFormDataContent();
                    //var fileContent = new StreamContent(file.OpenReadStream());
                    //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    //content.Add(content: new StringContent(path), name: "dir");
                    //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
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

                    uploadResult.FileName = unstrustedFileName;
                    uploadResult.StorageFileName = trustedFileNameForStorage;
                    uploadResult.ContentType = file.ContentType;
                    uploadResult.UploadDate = DateTime.Now;

                    PtStatus.Files.Add(uploadResult);
                }
            }

            context.PartStatuses.Add(PtStatus);

            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPut]
        public async Task<ActionResult> Update([FromForm] PrtStsDto status)
        {
            var sts = await context.PartStatuses.Include(p=>p.Pir).Include(p=>p.Files).FirstOrDefaultAsync(p=>p.StatusID == status.StatusId);

            if (sts == null)
                return NotFound();

            string path = string.Empty;

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                path = $"uploads\\PSFiles\\{status.CtrlNmbr}";
            }
            else
            {
                path = Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{status.CtrlNmbr}");
            }

            #region local
            //var path = Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{status.CtrlNmbr}");
            #endregion

            #region remote
            //var path = $"uploads\\PSFiles\\{status.CtrlNmbr}";
            #endregion

            if (status.FilesToDelete != null)
            {
                foreach (var id in status.FilesToDelete)
                {
                    var single = sts.Files.FirstOrDefault(p => p.FileUploadId == id);

                    string FFpath = string.Empty;

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={single.StorageFileName}");
                    }
                    else
                    {
                        FFpath = Path.Combine(path, single.StorageFileName);
                    }

                    #region local
                    //var FFpath = Path.Combine(path, single.StorageFileName);

                    if (Directory.Exists(path))
                    {

                        if (System.IO.File.Exists(FFpath))
                        {
                            System.IO.File.Delete(FFpath);
                        }
                        if (Directory.GetFiles(path).Length == 0)
                            Directory.Delete(path);
                    }
                    #endregion

                    #region remote
                    //await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={single.StorageFileName}");
                    #endregion

                    sts.Files.Remove(single);
                    context.FileUpload.Remove(single);
                }
            }

            if (status.Files != null)
            {
                sts.Files ??= new List<FileUpload>();

                if (!_appSettings.Enviroment.IsSuppliersTarget)
                {
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                }

                #region local
                //if (!Directory.Exists(path))
                //{
                //    Directory.CreateDirectory(path);
                //}
                #endregion

                foreach (var file in status.Files)
                {
                    var uploadResult = new FileUpload();
                    string trustedFileNameForStorage = string.Empty;
                    var unstrustedFileName = file.FileName;

                    trustedFileNameForStorage = Path.GetRandomFileName();

                    if (_appSettings.Enviroment.IsSuppliersTarget)
                    {
                        using var content = new MultipartFormDataContent();
                        var fileContent = new StreamContent(file.OpenReadStream());
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                        content.Add(content: new StringContent(path), name: "dir");
                        content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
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
                        var finalpath = Path.Combine(path, trustedFileNameForStorage);

                        await using FileStream fs = new(finalpath, FileMode.Create);
                        await file.CopyToAsync(fs);
                    }

                    #region local
                    //var finalpath = Path.Combine(path, trustedFileNameForStorage);

                    //await using FileStream fs = new(finalpath, FileMode.Create);
                    //await file.CopyToAsync(fs);
                    #endregion

                    #region remote
                    //using var content = new MultipartFormDataContent();
                    //var fileContent = new StreamContent(file.OpenReadStream());
                    //fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                    //content.Add(content: new StringContent(path), name: "dir");
                    //content.Add(content: new StringContent(trustedFileNameForStorage), name: "trusted");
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

                    uploadResult.FileName = unstrustedFileName;
                    uploadResult.StorageFileName = trustedFileNameForStorage;
                    uploadResult.ContentType = file.ContentType;
                    uploadResult.UploadDate = DateTime.Now;

                    sts.Files.Add(uploadResult);
                }
            }

            context.Update(sts);

            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("SaveLocation/{id}")]
        public async Task<ActionResult> SaveLocation(int id, string? text)
        {
            var PS = context.PartStatuses.FirstOrDefault(p => p.StatusID == id);
            if (PS == null)
            {
                return NotFound();
            }

            context.Entry(PS).State = EntityState.Unchanged;
            context.Entry(PS).Property(p=>p.Location).CurrentValue = text??string.Empty;

            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch]
        public async Task<ActionResult> DeleteFile(int sid, int sfid, string clnm)
        {
            var std = await context.PartStatuses.Include(p => p.Files).FirstOrDefaultAsync(p=>p.StatusID == sid);

            var SF = std.Files.FirstOrDefault(p=>p.FileUploadId == sfid);

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                var path = $"uploads\\PSFiles\\{clnm}";
                await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={SF.StorageFileName}");
            }
            else
            {
                var path = Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{clnm}");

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
            //var path = Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{clnm}");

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
            //var path = $"uploads\\PSFiles\\{clnm}";
            //await http.GetAsync($"ServerFiles/DeleteFile?dir={path}&&name={SF.StorageFileName}");
            #endregion

            std.Files.Remove(SF);
            context.FileUpload.Remove(SF);

            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var ps = await context.PartStatuses.FirstOrDefaultAsync(p => p.StatusID == id);

            ps.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var ps = await context.PartStatuses.Include(e => e.Files).Include(p=>p.Pir).FirstOrDefaultAsync(p => p.StatusID == id);

            if (_appSettings.Enviroment.IsSuppliersTarget)
            {
                var dir = $"uploads\\PSFiles\\{ps.Pir.ControlNumber}";
                var response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={dir}");
                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
                }
            }
            else
            {
                var basePath = System.IO.Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{ps.Pir.ControlNumber}");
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
            //var basePath = System.IO.Path.Combine(_appSettings.FilePath, $"uploads\\PSFiles\\{ps.Pir.ControlNumber}");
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
            //var dir = $"uploads\\PSFiles\\{ps.Pir.ControlNumber}";
            //var response = await http.GetAsync($"ServerFiles/DeleteDirectory?dir={dir}");
            //if (!response.IsSuccessStatusCode)
            //{
            //    return StatusCode(((int)HttpStatusCode.InternalServerError), "Problem Removing files");
            //}
            #endregion

            foreach (var rscrs in ps.Files)
            {
                context.Remove(rscrs);
            }

            context.Remove(ps);
            await context.SaveChangesAsync();

            return Ok();
        }
    }
}
