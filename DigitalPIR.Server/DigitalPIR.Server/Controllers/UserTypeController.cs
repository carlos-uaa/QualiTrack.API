using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserTypeController : Controller
    {
        private readonly DatabaseContext context;
        public UserTypeController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserType>>> Get()
        {
            return await context.UserTypes.Where(p=>p.IsActive == true).ToListAsync();
        }

        [HttpGet("{id}", Name = "GetUserType")]
        public async Task<ActionResult<UserType>> GetUserType(int id)
        {
            return await context.UserTypes.FirstOrDefaultAsync(x => x.UserTypeID == id);
        }

        [HttpPost]
        public async Task<UserType?> PostUser(UserType type)
        {
            context.Add(type);
            await context.SaveChangesAsync();
            return (UserType)new CreatedAtRouteResult("GetUserType", new { id = type.UserTypeID }, type).Value;
        }

        [HttpPut]
        public async Task<UserType?> Put(UserType type)
        {
            context.Entry(type).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return (UserType)new CreatedAtRouteResult("GetUserType", new { id = type.UserTypeID }, type).Value;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var type = new UserType { UserTypeID = id };
            context.Remove(type);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.UserTypes.FirstOrDefaultAsync(p => p.UserTypeID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
