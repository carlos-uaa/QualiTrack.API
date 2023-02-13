using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly DatabaseContext context;

        public CompaniesController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Company>>> Get()
        {
            return await context.Companies.ToListAsync();
        }

        [HttpGet("{id}", Name = "getCompany")]
        public async Task<ActionResult<Company>> Get(int id)
        {
            return await context.Companies.FirstOrDefaultAsync(x => x.CompanyID == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Company company)
        {
            context.Add(company);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getCompany", new { id = company.CompanyID }, company);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Company company)
        {
            context.Entry(company).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getCompany", new { id = company.CompanyID }, company); ;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var company = new Company { CompanyID = id };
            context.Remove(company);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
