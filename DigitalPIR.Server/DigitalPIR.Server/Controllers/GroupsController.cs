using DigitalPIR.Server.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GroupsController : ControllerBase
    {
        private readonly DatabaseContext context;

        public GroupsController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Groups>>> Get()
        {
            return await context.Groups.Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("bin")]
        public async Task<ActionResult<List<Groups>>> GetDeleted()
        {
            return await context.Groups.Where(p => p.IsActive == false).ToListAsync();
        }

        [HttpGet("{id}", Name = "getGroup")]
        public async Task<ActionResult<Groups>> Get(int id)
        {
            return await context.Groups.FirstOrDefaultAsync(x => x.GroupID == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(Groups group)
        {
            context.Add(group);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getGroup", new { id = group.GroupID }, group);
        }

        [HttpPut]
        public async Task<ActionResult> Put(Groups group)
        {
            context.Entry(group).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getGroup", new { id = group.GroupID }, group); ;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var group = context.Groups.FirstOrDefaultAsync(g => g.GroupID == id);
            context.Remove(group);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.Groups.FirstOrDefaultAsync(p => p.GroupID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
