using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.DTOs;
using AutoMapper;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Extensions.Hosting;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.AspNetCore.StaticFiles;
using DocumentFormat.OpenXml.Drawing.Charts;
using Newtonsoft.Json;
using System.Text.Json;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PIRsController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IMapper mapper;
        private readonly IWebHostEnvironment _environment;
        public PIRsController(DatabaseContext context, IMapper mapper, IWebHostEnvironment environment)
        {
            _context = context;
            this.mapper = mapper;
            _environment = environment;
        }

        // GET: PIRs
        [HttpGet]
        public async Task<ActionResult<List<PIR>>> Get()
        {
            return await _context.PIR.Include(e => e.Company)
                                        .Include(e=>e.MadeBy)
                                        .Include(e=>e.Staff)
                                        .Include(e=>e.CompanyStaff)
                                        .Include(e=>e.Parts)
                                        .Include(e=>e.Model)
                                        .Include(e=>e.Category)
                                        .Include(e=>e.Supplier)
                                        .Include(e=>e.Resources)
                                        .Include(e=>e.Parts)
                                        .ThenInclude(e=>e.PartInfo)
                                        .ToListAsync();
        }

        // GET: PIRs/Details/5
        [HttpGet("{id}", Name = "getPIR")]
        public async Task<ActionResult<PIR>> Details(int? id)
        {
            if (id == null || _context.PIR == null)
            {
                return NotFound();
            }

            var pIR = await _context.PIR
                .Include(e => e.Category)
                .Include(e => e.Company.CompanyID)
                //.Include(e => e.Company.Flags)
                .Include(e => e.CompanyStaff)
                .Include(e => e.Staff)
                .Include(e => e.MadeBy)
                .Include(e => e.Model)
                .Include(e => e.Parts)
                .Include(e => e.Resources)
                .Include(e => e.ShippingInformation)
                .Include(e => e.Supplier)
                .Include(e => e.Supplier.Contacts)
                .FirstOrDefaultAsync(m => m.PIRID == id);
            if (pIR == null)
            {
                return NotFound();
            }

            return pIR;
        }

        [HttpPost]
        //[RequestFormLimits(ValueCountLimit = 2000)]
        //[Consumes("application/x-www-form-urlencoded")]
        //[ValidateAntiForgeryToken]
        public async Task<int> Create([FromForm]PostPirDataDto request)
        {
            List<ReviewedPartsDto> revieweds = System.Text.Json.JsonSerializer.Deserialize<List<ReviewedPartsDto>>(request.pir.PartsString);

            PIR _pir = mapper.Map<PIR>(request.pir);
            string host = Request.Host.ToString();
            string directory = System.IO.Path.Combine("Resources", _pir.ControlNumber);
            string dbPath = System.IO.Path.Combine(host, directory);
            string basePath = System.IO.Path.Combine(_environment.ContentRootPath, "wwwroot", directory);

            _pir.Company = await _context.Companies.Include(c=>c.Flags).FirstOrDefaultAsync(c=>c.CompanyID == request.pir.CompanyID);
            _pir.CompanyStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            _pir.MadeBy = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.MadeByUserID);
            _pir.Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            _pir.Model = await _context.VehicleModels.FirstOrDefaultAsync(m => m.ModelID == request.pir.ModelID);
            _pir.Category = await _context.DefectsCategories.FirstOrDefaultAsync(d => d.DefectID == request.pir.CategoryID);
            _pir.Supplier = await _context.Suppliers.FirstOrDefaultAsync(d=>d.SupplierID == request.pir.SupplierID);

            if (request.pir.ScrapAt == 1)
            {
                _pir.ShippingInformation = null;
            }
                

            foreach(var item in revieweds)
            {
                var part = new ReviewedParts();
                part = mapper.Map<ReviewedParts>(item);
                part.PartInfo = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                _pir.Parts.Add(part);
            }

            try
            {
                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);
            }
            catch (Exception ex)
            {
                // handle them here
            }

            foreach (var file in request.Files)
            {
                string dbFilePath = System.IO.Path.Combine(dbPath, file.FileName);
                string filePath = System.IO.Path.Combine(basePath, file.FileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                string contentType = "";
                if (file.ContentType.StartsWith("image/"))
                {
                    contentType = "img";
                }
                else if (file.ContentType.StartsWith("video/"))
                {
                    contentType = "vdo";
                }
                _pir.Resources.Add(new ResourceUri { Uri = dbFilePath, type = contentType });
            }

            _context.PIR.Add(_pir);

            await _context.SaveChangesAsync();



            return _pir.PIRID;
        }

        [HttpPut]
        //[RequestFormLimits(ValueCountLimit = 2000, Order = 1)]
        //[Consumes("application/x-www-form-urlencoded")]
        public async Task<ActionResult> Put([FromForm]PostPirDataDto request)
        {
            List<ReviewedPartsDto> revieweds = System.Text.Json.JsonSerializer.Deserialize<List<ReviewedPartsDto>>(request.pir.PartsString);

            PIR pir = await _context.PIR.Include(p=>p.Resources).FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            var resources = pir.Resources;
            pir = mapper.Map<PIR>(request.pir);
            pir.Resources = resources;
            string host = Request.Host.ToString();
            string directory = System.IO.Path.Combine("Resources", pir.ControlNumber);
            string dbPath = System.IO.Path.Combine(host, directory);
            string basePath = System.IO.Path.Combine(_environment.ContentRootPath, "wwwroot", directory);

            pir.Company = await _context.Companies.Include(c => c.Flags).FirstOrDefaultAsync(c => c.CompanyID == request.pir.CompanyID);
            pir.CompanyStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            pir.MadeBy = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.MadeByUserID);
            pir.Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            pir.Model = await _context.VehicleModels.FirstOrDefaultAsync(m => m.ModelID == request.pir.ModelID);
            pir.Category = await _context.DefectsCategories.FirstOrDefaultAsync(d => d.DefectID == request.pir.CategoryID);
            if (request.pir.ScrapAt == 1)
            {
                //in the future if the option is changed from scrap at supplier to scrap at compas 
                //Add the necessary steps to remove the relation
                pir.ShippingInformation = null;
            }


            foreach (var item in revieweds)
            {
                var part = new ReviewedParts();
                part = mapper.Map<ReviewedParts>(item);
                part.PartInfo = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                pir.Parts.Add(part);
            }

            foreach (var item in pir.Resources)
            {
                if (!request.pir.OldFileIDs.Contains(item.Id))
                {
                    pir.Resources.Remove(item);
                }
            }

            try
            {
                if (!Directory.Exists(basePath))
                    Directory.CreateDirectory(basePath);
            }
            catch (Exception ex)
            {
                // handle them here
            }

            foreach (var file in request.Files)
            {
                string dbFilePath = System.IO.Path.Combine(dbPath, file.FileName);
                string filePath = System.IO.Path.Combine(basePath, file.FileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                string contentType = "";
                if (file.ContentType.StartsWith("image/"))
                {
                    contentType = "img";
                }
                else if (file.ContentType.StartsWith("video/"))
                {
                    contentType = "vdo";
                }
                pir.Resources.Add(new ResourceUri { Uri = dbFilePath, type = contentType });
            }

            //PIR_EditionHistory historyEntry = new PIR_EditionHistory { Pir = pir, EditedBy };

            //_context.Entry(pir).State = EntityState.Modified;
            _context.Update(pir);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPatch]
        public async Task<ActionResult> ChangeState(PatchPirState request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.PIRID);
            pir.Status = request.state;

            _context.Entry(pir).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }
            //// GET: PIRs/Edit/5
            //public async Task<IActionResult> Edit(int? id)
            //{
            //    if (id == null || _context.PIR == null)
            //    {
            //        return NotFound();
            //    }

            //    var pIR = await _context.PIR.FindAsync(id);
            //    if (pIR == null)
            //    {
            //        return NotFound();
            //    }
            //    return View(pIR);
            //}

        protected async Task<ActionResult> LogicDelete(int id)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == id);

            pir.isActive = false;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var pir = await _context.PIR.Include(e => e.Resources).FirstOrDefaultAsync(p => p.PIRID == id);

            var basePath = System.IO.Path.Combine(_environment.ContentRootPath, "wwwroot", "Resources", pir.ControlNumber);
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
            }

            foreach(var rscrs in pir.Resources)
            {
                _context.Remove(rscrs);
            }

            _context.Remove(pir);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    public class PostPirDataDto
    {
        public List<IFormFile> Files { get; set; }
        public int? PIRID { get; set; }
        public PirDto pir { get; set; }
    }

    public class PatchPirState
    {
        public int PIRID { get; set; }
        public int state { get; set; }
    }
}
