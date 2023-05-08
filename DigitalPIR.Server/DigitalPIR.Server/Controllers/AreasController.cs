using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AreasController : ControllerBase
    {
        private readonly DatabaseContext context;

        public AreasController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Areas>>> Get()
        {
            return await context.Areas.ToListAsync();
        }

        [HttpGet("{id}", Name = "getArea")]
        public async Task<ActionResult<Areas>> Get(int id)
        {
            return await context.Areas.FirstOrDefaultAsync(x => x.AreaID == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Areas area)
        {
            context.Add(area);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getArea", new { id = area.AreaID }, area);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Areas area)
        {
            context.Entry(area).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getArea", new { id = area.AreaID }, area); ;
        }

        [HttpDelete("{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var area = new Areas { AreaID = id };
            context.Remove(area);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
