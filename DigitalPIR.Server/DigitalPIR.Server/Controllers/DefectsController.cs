using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using DocumentFormat.OpenXml.InkML;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DefectsController : ControllerBase
    {
        public readonly DatabaseContext context;
        public DefectsController(DatabaseContext context) {
            this.context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<DefectsCategory>>> Get()
        {
            return await context.DefectsCategories.Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("{id}", Name="getDefect")] 
        public async Task<ActionResult<DefectsCategory>> Get ( int id)
        {
            return await context.DefectsCategories.FirstOrDefaultAsync(x => x.DefectID == id);
        }
        
        [HttpGet("ByDescription/{description}")] 
        public async Task<ActionResult<DefectsCategory>> GetByDescription (string description)
        {
            return await context.DefectsCategories.Where(d => d.IsActive == true).FirstOrDefaultAsync(x => x.Description == description);
        }

        [HttpGet("CodeSearch")]
        public async Task<IActionResult> SearchDefects([FromQuery] string query)
        {
            var defectsQuery = context.DefectsCategories.Where(d => d.IsActive == true).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                defectsQuery = defectsQuery.Where(d => d.Code.Contains(query) || d.Description.Contains(query));
            }

            var defects = await defectsQuery
                .Select(d => new DefectsCategory
                {
                    DefectID = d.DefectID,
                    Description = d.Description,
                    Code = d.Code,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return Ok(defects);
        }

        [HttpPost]
        public async Task<ActionResult> Post(DefectsCategory defect)
        {
            defect.Code = defect.Code.ToUpper();
            defect.Description = defect.Description.ToUpper();
            context.Add(defect);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getDefect", new { id = defect.DefectID }, defect);
        }

        [HttpPut]
        public async Task<ActionResult> Put (DefectsCategory defect)
        {
            defect.Code = defect.Code.ToUpper();
            defect.Description = defect.Description.ToUpper();
            context.Entry(defect).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getDefect", new { id = defect.DefectID }, defect); ;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var defect = new DefectsCategory { DefectID = id};
            context.Remove(defect);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.DefectsCategories.FirstOrDefaultAsync(p => p.DefectID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
