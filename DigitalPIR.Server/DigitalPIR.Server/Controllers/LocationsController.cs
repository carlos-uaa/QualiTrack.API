using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LocationsController : ControllerBase
    {
        private readonly DatabaseContext context;

        public LocationsController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Locations>>> Get()
        {
            return await context.Locations.Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("bin")]
        public async Task<ActionResult<List<Locations>>> GetDeleted()
        {
            return await context.Locations.Where(p => p.IsActive == false).ToListAsync();
        }

        [HttpGet("{id}", Name = "getLocation")]
        public async Task<ActionResult<Locations>> Get(int id)
        {
            return await context.Locations.FirstOrDefaultAsync(x => x.LocationID == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Locations location)
        {
            context.Add(location);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getLocation", new { id = location.LocationID }, location);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Locations location)
        {
            context.Entry(location).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getArea", new { id = location.LocationID }, location); ;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var location = new Locations { LocationID = id };
            context.Remove(location);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.Locations.FirstOrDefaultAsync(p => p.LocationID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
