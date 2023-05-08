using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContactGroupController : ControllerBase
    {
        public readonly DatabaseContext context;
        public ContactGroupController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<ContactGroup>>> Get()
        {
            return await context.ContactGroups.ToListAsync();
        }

        [HttpGet("{id}", Name = "GetContactGroup")]
        public async Task<ActionResult<ContactGroup>> Get(int id)
        {
            return await context.ContactGroups.FirstOrDefaultAsync(x => x.ContactGroupId == id);
        }

        [HttpPost]
        public async Task<ActionResult<ContactGroup?>> Post(ContactGroup group)
        {
            context.Add(group);
            await context.SaveChangesAsync();
            return (ContactGroup)new CreatedAtRouteResult("GetContactGroup", new { id = group.ContactGroupId }, group).Value;
        }

        [HttpPut]
        public async Task<ActionResult<ContactGroup?>> Put(ContactGroup group)
        {
            context.Entry(group).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return (ContactGroup)new CreatedAtRouteResult("GetSupplier", new { id = group.ContactGroupId }, group).Value;
        }

        [HttpDelete("{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var group = new ContactGroup { ContactGroupId = id };
            context.Remove(group);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
