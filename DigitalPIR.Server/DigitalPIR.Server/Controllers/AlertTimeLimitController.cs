using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.DTOs;


namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AlertTimeLimitController : ControllerBase
    {
        private readonly DatabaseContext context;

        public AlertTimeLimitController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<AlertTimeLimit>>> Get()
        {
            return await context.AlertTimeLimits.Where(a => a.IsActive == true).ToListAsync();
        }

        [HttpGet("bin")]
        public async Task<ActionResult<List<AlertTimeLimit>>> GetDeleted()
        {
            return await context.AlertTimeLimits.Where(p => p.IsActive == false).ToListAsync();
        }

        [HttpGet("{id}", Name = "getAlert")]
        public async Task<ActionResult<AlertTimeLimit>> Get(int id)
        {
            return await context.AlertTimeLimits.FirstOrDefaultAsync(x => x.AlertTimeID == id);
        }

        //[HttpPost]
        //public async Task<ActionResult> Post(AlertTimeLimit alert)
        //{
        //    context.Add(alert);
        //    await context.SaveChangesAsync();
        //    return new CreatedAtRouteResult("getAlert", new { id = alert.AlertTimeID }, alert);
        //}

        [HttpPut]
        public async Task<ActionResult> Put(AlertTimeLimitDto oldAlert)
        {
            AlertTimeLimit? alert = await context.AlertTimeLimits.FirstOrDefaultAsync(x => x.AlertTimeID == oldAlert.AlertTimeID);

            if(alert != null) 
            { 
                alert.Overdue = oldAlert.Overdue;
                alert.OnTime = oldAlert.OnTime;
            }
            else
            {
                return NotFound();
            }

            context.Entry(alert).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getAlert", new { id = alert.AlertTimeID }, alert); 
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var alert = new AlertTimeLimit { AlertTimeID = id };
            context.Remove(alert);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.AlertTimeLimits.FirstOrDefaultAsync(p => p.AlertTimeID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
