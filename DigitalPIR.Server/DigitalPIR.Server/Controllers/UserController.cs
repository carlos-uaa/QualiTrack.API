using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        public UserController(DatabaseContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<Users>>> GetUsers()
        {
            return await context.Users.ToListAsync();
        }

        [HttpGet("{id}", Name = "GetUser")]
        public async Task<ActionResult<Users>> GetUser(int id)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.UserID == id);
        }

        [HttpPost]
        public async Task<Users?> PostUser(Users user)
        {
            var type = context.UserTypes.FirstOrDefault(x => x.UserTypeID == user.UserTypeID);
            user.UserTypeID = type.UserTypeID;
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return (Users)new CreatedAtRouteResult("GetUser", new { id = user.UserID }, user).Value;
        }

        [HttpPut]
        public async Task<Users?> Put(Users user)
        {
            context.Entry(user).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return (Users)new CreatedAtRouteResult("GetUser", new { id = user.UserID }, user).Value;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var user = new Users { UserID = id };
            context.Remove(user);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
