using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PartMasterController : ControllerBase
    {
        private readonly DatabaseContext context;

        public PartMasterController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PartMaster>>> Get()
        {
            return await context.PartsMaster.ToListAsync();
        }

        [HttpGet("{partNumber}", Name = "getPart")]
        public async Task<ActionResult<PartMaster>> Get (string partNumber)
        {
            return await context.PartsMaster.FirstOrDefaultAsync(x => x.PartNumber == partNumber);
        }

        [HttpPost]
        public async Task<ActionResult> Post(PartMaster part)
        {
            context.Add(part);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partNumber = part.PartNumber }, part);
        }

        [HttpPut]
        public async Task<ActionResult> Put (PartMaster part)
        {
            context.Entry(part).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partNumber = part.PartNumber }, part);
        }

        [HttpDelete("{partNumber}")]
        public async Task<ActionResult> Delete (string partNumber)
        {
            var part = new PartMaster { PartNumber = partNumber };
            context.Remove(part);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
