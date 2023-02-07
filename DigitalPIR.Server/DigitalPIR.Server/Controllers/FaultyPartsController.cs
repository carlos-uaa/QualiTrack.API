using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FaultyPartsController : ControllerBase
    {
        private readonly DatabaseContext context;

        public FaultyPartsController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<FaultyPart>>> Get()
        {
            return await context.FaultyParts.ToListAsync();
        }

        [HttpGet("{id}", Name = "getFaultyOart")]
        public async Task<ActionResult<FaultyPart>> Get(int id)
        {
            return await context.FaultyParts.FirstOrDefaultAsync(x => x.FaultyPartId == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(FaultyPart faultyPart)
        {
            context.Add(faultyPart);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getFaultyPart", new { id = faultyPart.FaultyPartId }, faultyPart);
        }

        [HttpPut]
        public async Task<ActionResult> Put(FaultyPart faultyPart)
        {
            context.Entry(faultyPart).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getDefect", new { id = faultyPart.FaultyPartId }, faultyPart); ;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var faultyPart = new FaultyPart() { FaultyPartId = id };
            context.Remove(faultyPart);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
