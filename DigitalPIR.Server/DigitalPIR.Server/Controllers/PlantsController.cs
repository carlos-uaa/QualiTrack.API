using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlantsController : ControllerBase
    {
        private readonly DatabaseContext context;
        public PlantsController(DatabaseContext context) {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Plants>>> Get()
        {
            return await context.Plants.ToListAsync();
        }

        [HttpGet("{id}", Name = "getPlant")]
        public async Task<ActionResult<Plants>> Get(int id)
        {
            return await context.Plants.FirstOrDefaultAsync(x => x.PlantID == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Plants plant)
        {
            context.Add(plant);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPlant", new { id = plant.PlantID }, plant);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Plants plant)
        {
            context.Entry(plant).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPlant", new { id = plant.PlantID }, plant); ;
        }

        [HttpDelete("{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var plant = new Plants { PlantID = id };
            context.Remove(plant);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
