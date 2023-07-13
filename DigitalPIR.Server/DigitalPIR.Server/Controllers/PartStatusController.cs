using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mime;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PartStatusController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IWebHostEnvironment _env;

        public PartStatusController(DatabaseContext context, IWebHostEnvironment environment)
        {
            this.context = context;
            _env = environment;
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
                    PDSN_RAN_VIN = p.PDSN_RAN_VIN,
                    VIN_TRIM = p.VIN_TRIM,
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

            var path = Path.Combine(_env.ContentRootPath, $"uploads\\PSFiles\\{status.CtrlNmbr}");
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            if (status.Files != null)
            {
                foreach (var file in status.Files)
                {
                    var uploadResult = new FileUpload();
                    string trustedFileNameForStorage = string.Empty;
                    var unstrustedFileName = file.FileName;

                    trustedFileNameForStorage = Path.GetRandomFileName();
                    var finalpath = Path.Combine(path, trustedFileNameForStorage);

                    await using FileStream fs = new(finalpath, FileMode.Create);
                    await file.CopyToAsync(fs);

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

            var path = Path.Combine(_env.ContentRootPath, $"uploads\\PSFiles\\{status.CtrlNmbr}");

            if (status.FilesToDelete != null)
            {
                foreach (var id in status.FilesToDelete)
                {
                    var single = sts.Files.FirstOrDefault(p => p.FileUploadId == id);

                    var FFpath = Path.Combine(path, single.StorageFileName);

                    if (Directory.Exists(path))
                    {

                        if (System.IO.File.Exists(FFpath))
                        {
                            System.IO.File.Delete(FFpath);
                        }
                        if (Directory.GetFiles(path).Length == 0)
                            Directory.Delete(path);
                    }

                    sts.Files.Remove(single);
                    context.FileUpload.Remove(single);
                }
            }

            if (!Directory.Exists(path) && status.Files != null)
            {
                Directory.CreateDirectory(path);
            }

            foreach (var file in status.Files)
            {
                var uploadResult = new FileUpload();
                string trustedFileNameForStorage = string.Empty;
                var unstrustedFileName = file.FileName;

                trustedFileNameForStorage = Path.GetRandomFileName();
                var finalpath = Path.Combine(path, trustedFileNameForStorage);

                await using FileStream fs = new(finalpath, FileMode.Create);
                await file.CopyToAsync(fs);

                uploadResult.FileName = unstrustedFileName;
                uploadResult.StorageFileName = trustedFileNameForStorage;
                uploadResult.ContentType = file.ContentType;
                uploadResult.UploadDate = DateTime.Now;

                sts.Files.Add(uploadResult);
            }

            context.Update(sts);

            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch]
        public async Task<ActionResult> DeleteFile(int sid, int sfid, string clnm)
        {
            var std = await context.PartStatuses.Include(p => p.Files).FirstOrDefaultAsync(p=>p.StatusID == sid);

            var SF = std.Files.FirstOrDefault(p=>p.FileUploadId == sfid);

            var path = Path.Combine(_env.ContentRootPath, $"uploads\\PSFiles\\{clnm}");
            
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

            var basePath = System.IO.Path.Combine(_env.ContentRootPath, $"uploads\\PSFiles\\{ps.Pir.ControlNumber}");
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
