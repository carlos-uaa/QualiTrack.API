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
            return await context.AlertTimeLimits.ToListAsync();
        }

        [HttpGet("{id}", Name = "getAlert")]
        public async Task<ActionResult<AlertTimeLimit>> Get(int id)
        {
            return await context.AlertTimeLimits.FirstOrDefaultAsync(x => x.AlerTimeID == id);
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
            AlertTimeLimit? alert = await context.AlertTimeLimits.FirstOrDefaultAsync(x => x.AlerTimeID == oldAlert.AlertTimeID);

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
            return new CreatedAtRouteResult("getAlert", new { id = alert.AlerTimeID }, alert); ;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var alert = new AlertTimeLimit { AlerTimeID = id };
            context.Remove(alert);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
