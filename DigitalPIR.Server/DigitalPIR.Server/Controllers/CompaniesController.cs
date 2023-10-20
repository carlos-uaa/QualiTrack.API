using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        public CompaniesController(DatabaseContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<Company>>> Get()
        {
            return await context.Companies.Include(e=> e.Flags).Where(p=>p.IsActive==true).ToListAsync();
        }

        [HttpGet("{id}", Name = "getCompany")]
        public async Task<ActionResult<Company>> Get(int id)
        {
            return Ok(await context.Companies.Include(e => e.Flags).Include(p=>p.Flags.DocumentationAlert).FirstOrDefaultAsync(x => x.CompanyID == id));
        }
        
        [HttpGet("ByName/{name}")]
        public async Task<ActionResult<Company>> Get(string name)
        {
            return Ok(await context.Companies.Include(e => e.Flags).Include(p=>p.Flags.DocumentationAlert).Where(e => e.IsActive == true).FirstOrDefaultAsync(x => x.CompanyName == name));
        }

        [HttpPost]
        public async Task<ActionResult> Post(CompanyDto company)
        {
            if (company.Flags == null)
                return BadRequest();

            var alert = await context.AlertTimeLimits.FirstOrDefaultAsync(p=>p.AlertTimeID == company.Flags.AlertID);

            var _company = new Company
            {
                CompanyName = company.CompanyName,
                Description = company.Description,
                IsActive = true,
                Flags = mapper.Map<CompanyDataFlags>(company.Flags)
            };

            _company.Flags.DocumentationAlert = alert;

            context.Add(_company);

            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getCompany", new { id = _company.CompanyID }, _company);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Company company)
        {
            context.Entry(company).State = EntityState.Modified;
            context.Entry(company.Flags).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getCompany", new { id = company.CompanyID }, company); ;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var company = Get(id).Result.Value;
            var flags = company.Flags;
            context.Remove(company);
            context.Remove(flags);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.Companies.FirstOrDefaultAsync(p => p.CompanyID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
