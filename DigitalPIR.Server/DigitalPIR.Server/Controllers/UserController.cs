using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Cors;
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
            return await context.Users.Include(c => c.UserType).ToListAsync();

            //return await context.Users.ToListAsync();
        }

        [HttpGet("{id}", Name = "GetUser")]
        public async Task<ActionResult<Users>> GetUser(Guid id)
        {
            return await context.Users.Include(p=>p.UserType).FirstOrDefaultAsync(x => x.ID == id);
        }

        [HttpPost]
        public async Task<ActionResult<Users>> PostUser(UserDto user)
        {
            var type = await context.UserTypes.FindAsync(user.UserTypeID);

            if (type == null)
                return NotFound();

            var _user = new Users
            {
                DisplayName= user.DisplayName,
                ID = user.ID,
                JobTitle = user.JobTitle,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserPrincipalName = user.UserPrincipalName,
                UserType = type
            };

            //_user.UserTypeID = type.UserTypeID;
            //_user.UserType = type;

            context.Users.Add(_user);
            await context.SaveChangesAsync();
            return (Users)new CreatedAtRouteResult("GetUser", new { id = _user.UserID }, _user).Value;
        }

        [HttpPut]
        public async Task<Users?> Put(Users user)
        {
            context.Entry(user).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return (Users)new CreatedAtRouteResult("GetUser", new { id = user.UserID }, user).Value;
        }

        [HttpDelete("{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var user = context.Users.FirstOrDefault(p=>p.UserID == id);

            var parts = context.PartsMaster.Include(p => p.CompasStaff).Where(p => p.CompasStaff.UserID == id || p.MotherCompanyStaff.UserID == id).ToList();
            foreach (var item in parts)
            {
                if(item.CompasStaffUserID == id)
                {
                    item.CompasStaffUserID = null;
                    item.CompasStaff = null;

                    context.Entry(item).Property(p => p.CompasStaffUserID).IsModified = true;
                    context.Entry(item).Reference(p => p.CompasStaff).IsModified = true;
                }
                else if (item.MotherCompanyStaffUserID == id)
                {
                    item.MotherCompanyStaffUserID = null;
                    item.MotherCompanyStaff = null;

                    context.Entry(item).Property(p => p.MotherCompanyStaffUserID).IsModified = true;
                    context.Entry(item).Reference(p => p.MotherCompanyStaff).IsModified = true;
                }
            }
            await context.SaveChangesAsync();

            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
