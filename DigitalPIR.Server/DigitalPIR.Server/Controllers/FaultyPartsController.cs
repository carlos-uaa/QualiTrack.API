using Azure.Core;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FaultyPartsController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IWebHostEnvironment _env;

        public FaultyPartsController(DatabaseContext context, IWebHostEnvironment env)
        {
            this.context = context;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult<List<FaultyPart>>> Get()
        {
            return await context.FaultyParts.Include(f => f.Evidence).Include(f => f.Part).ThenInclude(f => f.Model).Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("{id}", Name = "getFaultyPart")]
        public async Task<ActionResult<FaultyPart>> Get(int id)
        {
            return await context.FaultyParts.Include(f => f.Evidence).Include(f => f.Part).ThenInclude(f => f.Model).FirstOrDefaultAsync(x => x.FaultyPartId == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(FaultyPartsDTO request)
        {
            var faultyPart = new FaultyPart();

            faultyPart.Part = await context.PartsMaster.Where(p => p.PartID == request.PartID).FirstOrDefaultAsync();
            faultyPart.Quantity = request.Quantity;
            faultyPart.AreaDetected = request.AreaDetected;
            faultyPart.NotifyPQA = request.NotifyPQA;
            //faultyPart.Evidence = request.Evidence;


            context.Add(faultyPart);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getFaultyPart", new { id = faultyPart.FaultyPartId }, faultyPart);
        }

        [HttpPut]
        public async Task<ActionResult> Put(FaultyPartsDTO request)
        {
            var faultyPart = await context.FaultyParts.Where(f => f.FaultyPartId == request.FaultyPartId).FirstOrDefaultAsync();

            faultyPart.Part = await context.PartsMaster.Where(p => p.PartID == request.PartID).FirstOrDefaultAsync();
            faultyPart.Quantity = request.Quantity;
            faultyPart.AreaDetected = request.AreaDetected;
            faultyPart.NotifyPQA = request.NotifyPQA;
            //faultyPart.Evidence = request.Evidence;

            context.Entry(faultyPart).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getFaultyPart", new { id = faultyPart.FaultyPartId }, faultyPart); 
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var faultyPart = new FaultyPart() { FaultyPartId = id };
            context.Remove(faultyPart);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.FaultyParts.FirstOrDefaultAsync(p => p.FaultyPartId == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("{fPartId}/evidence/remove")]
        public async Task<ActionResult<int>> RemoveEvidence(int fPartId, [FromBody] int fileUploadId)
        {

            FaultyPart fPart = await context.FaultyParts.Where(p => p.FaultyPartId == fPartId).FirstOrDefaultAsync();
            FileUpload file = await context.FileUpload.Where(f => f.FileUploadId == fileUploadId).FirstOrDefaultAsync();

            if (fPart == null)
            {
                return NotFound("No Faulty Part Exists");
            }

            fPart.Evidence.Remove(file);
            await context.SaveChangesAsync();

            return Ok();
        }

        [EnableCors]
        [HttpGet("Evidence/{fileid}")]
        public async Task<IActionResult> DownloadEvidence(int fileid)
        {
            FileUpload FileInfo = await context.FileUpload.Where(f => f.FileUploadId == fileid).FirstOrDefaultAsync();

            if (FileInfo is not null)
            {
                var path = Path.Combine(_env.ContentRootPath, "uploads\\fPartsEvidence", FileInfo.StorageFileName);

                var memory = new MemoryStream();
                using (var stream = new FileStream(path, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;
                return File(memory, FileInfo.ContentType, Path.GetFileName(path));


            }
            return NotFound("Error File download");
        }

        [HttpPost("UploadEvidences")]
        public async Task<ActionResult<FileUpload>> UploadEvidences(int fPartId, IFormFile file)
        {
            var uploadResult = new FileUpload();
            string trustedFileNameForStorage = string.Empty;
            var unstrustedFileName = file.FileName;

            trustedFileNameForStorage = Path.GetRandomFileName();
            var path = Path.Combine(_env.ContentRootPath, "uploads\\fPartsEvidence", trustedFileNameForStorage);

            await using FileStream fs = new(path, FileMode.Create);
            await file.CopyToAsync(fs);

            uploadResult.FileName = unstrustedFileName;
            uploadResult.StorageFileName = trustedFileNameForStorage;
            uploadResult.ContentType = file.ContentType;
            uploadResult.UploadDate = DateTime.Now;

            context.Add(uploadResult);
            await context.SaveChangesAsync();
            FileUpload entity = await context.FileUpload.Where(f => f.FileUploadId == uploadResult.FileUploadId).FirstOrDefaultAsync();

            if (entity == null)
            {
                return NotFound("Not found the file");
            }

            FaultyPart faultyPart = await context.FaultyParts.Where(p => p.FaultyPartId == fPartId).FirstOrDefaultAsync();
            if (faultyPart != null)
            {
                if (faultyPart.Evidence != null)
                {
                    faultyPart.Evidence.Add(uploadResult);
                }
                else
                {
                    faultyPart.Evidence = new List<FileUpload>();
                    faultyPart.Evidence.Add(uploadResult);
                }
            }
            await context.SaveChangesAsync();

            return Ok(uploadResult);

        }
    }
}
