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
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([FromForm]PostPirDataDto request)
        {
            PIR _pir = mapper.Map<PIR>(request.pir);
            string host = Request.Host.ToString();
            string directory = Path.Combine("Resources", _pir.ControlNumber);
            string dbPath = Path.Combine(host, directory);
            string basePath = Path.Combine(_environment.ContentRootPath, "wwwroot", directory);

            _pir.Company = await _context.Companies.Include(c=>c.Flags).FirstOrDefaultAsync(c=>c.CompanyID == request.pir.CompanyID);
            _pir.CompanyStaff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            _pir.MadeBy = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.MadeByUserID);
            _pir.Staff = await _context.Users.FirstOrDefaultAsync(u => u.UserID == request.pir.StaffUserID);
            _pir.Model = await _context.VehicleModels.FirstOrDefaultAsync(m => m.ModelID == request.pir.ModelID);
            _pir.Category = await _context.DefectsCategories.FirstOrDefaultAsync(d => d.DefectID == request.pir.CategoryID);
            //if (_pir.Company == null)
            //    return new ContentResult() { Content = "The Company was not found", StatusCode = 404 };

            foreach(var item in request.pir.Parts)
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
                string dbFilePath = Path.Combine(dbPath, file.FileName);
                string filePath = Path.Combine(basePath, file.FileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                _pir.Resources.Add(new ResourceUri { Uri = dbFilePath });
            }

            _context.PIR.Add(_pir);

            await _context.SaveChangesAsync();



            return Ok();
        }

        [HttpPut]
        public async Task<PIR?> Put([FromForm]PostPirDataDto request)
        {
            var pir = await _context.PIR.FirstOrDefaultAsync(p => p.PIRID == request.pir.PIRID);
            return (PIR)new CreatedAtRouteResult("getPIR", new { id = pir.PIRID }, pir).Value;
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

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            //var pir = new PIR { PIRID = id };
            var pir = await _context.PIR.Include(e=>e.Resources).FirstOrDefaultAsync(p=>p.PIRID==id);
            var basePath = Path.Combine(_environment.ContentRootPath,"wwwroot","Resources",pir.ControlNumber);
            if (Directory.Exists(basePath))
            {
                var files = Directory.GetFiles(basePath);
                foreach(var file in files)
                {
                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                }
            }
            _context.Remove(pir);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

    public class PostPirDataDto
    {
        public List<IFormFile> Files { get; set; }
        public PirDto pir { get; set; }
    }
}
