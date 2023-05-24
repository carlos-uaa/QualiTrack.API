using Azure.Core;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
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
            return await context.FaultyParts.Include(p => p.Part).Include(p => p.PIR).Include(u => u.Staff).Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("{id}", Name = "getFaultyOart")]
        public async Task<ActionResult<FaultyPart>> Get(int id)
        {
            return await context.FaultyParts.FirstOrDefaultAsync(x => x.FaultyPartId == id);
        }

        [HttpPost]
        public async Task<ActionResult> Post(FaultyPartsDTO request)
        {
            var faultyPart = new FaultyPart();

            faultyPart.PIR = await context.PIR.Where(p => p.PIRID == request.PIRID).FirstOrDefaultAsync();
            faultyPart.Part = await context.PartsMaster.Where(p => p.PartID == request.PartID).FirstOrDefaultAsync();
            faultyPart.Staff = await context.Users.Where(p => p.UserID == request.StaffID).FirstOrDefaultAsync();
            faultyPart.Quantity = request.Quantity;
            faultyPart.AnalysisResponsable = request.AnalysisResponsable;
            faultyPart.Group = request.Group;
            faultyPart.Comments = request.Comments;


            context.Add(faultyPart);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getFaultyPart", new { id = faultyPart.FaultyPartId }, faultyPart);
        }

        [HttpPut]
        public async Task<ActionResult> Put(FaultyPartsDTO request)
        {
            var faultyPart = await context.FaultyParts.Where(f => f.FaultyPartId == request.FaultyPartId).FirstOrDefaultAsync();

            faultyPart.PIR = await context.PIR.Where(p => p.PIRID == request.PIRID).FirstOrDefaultAsync();
            faultyPart.Part = await context.PartsMaster.Where(p => p.PartID == request.PartID).FirstOrDefaultAsync();
            faultyPart.Staff = await context.Users.Where(p => p.UserID == request.StaffID).FirstOrDefaultAsync();
            faultyPart.Quantity = request.Quantity;
            faultyPart.AnalysisResponsable = request.AnalysisResponsable;
            faultyPart.Group = request.Group;
            faultyPart.Comments = request.Comments;

            context.Entry(faultyPart).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getDefect", new { id = faultyPart.FaultyPartId }, faultyPart); 
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var faultyPart = new FaultyPart() { FaultyPartId = id };
            context.Remove(faultyPart);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.FaultyParts.FirstOrDefaultAsync(p => p.FaultyPartId == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
