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

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PIRsController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IMapper mapper;

        public PIRsController(DatabaseContext context, IMapper mapper)
        {
            _context = context;
            this.mapper = mapper;
        }

        // GET: PIRs
        [HttpGet]
        public async Task<ActionResult<List<PIR>>> Get()
        {
            return await _context.PIR.Include(e => e.Company)
                                        .Include(e=>e.Company.Flags)
                                        .Include(e=>e.MadeBy)
                                        .ToListAsync();
        }

        // GET: PIRs/Details/5
        [HttpGet("{PirId}", Name = "getPIR")]
        public async Task<ActionResult<PIR>> Details(int? id)
        {
            if (id == null || _context.PIR == null)
            {
                return NotFound();
            }

            var pIR = await _context.PIR.FirstOrDefaultAsync(m => m.PIRID == id);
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
                var part = mapper.Map<ReviewedParts>(item);
                part.PartInfo = await _context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == item.PartID);
                _pir.Parts.Add(part);
            }

            _context.PIR.Add(_pir);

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

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var pir = new PIR { PIRID = id };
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
