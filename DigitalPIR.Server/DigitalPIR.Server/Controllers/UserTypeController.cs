using DigitalPIR.Server.DTOs;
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
        public async Task<ActionResult<List<UserTypeDto>>> Get()
        {
            return await context.UserTypes.Where(p => p.IsActive == true)
            .Select(s => new UserTypeDto{
                UserTypeID = s.UserTypeID,
                Description = s.Description,
                isPermited = s.isPermited,
                IsActive = s.IsActive
            }).ToListAsync();
        }

        [HttpGet("Permited")]
        public async Task<ActionResult<List<UserTypeDto>>> Permited()
        {
            return await context.UserTypes.Where(p => p.IsActive == true && p.isPermited == true)
            .Select(s => new UserTypeDto
            {
                UserTypeID = s.UserTypeID,
                Description = s.Description,
                isPermited = s.isPermited,
                IsActive = s.IsActive
            }).ToListAsync();
        }

        [HttpGet("{id}", Name = "GetUserType")]
        public async Task<ActionResult<UserType>> GetUserType(int id)
        {
            return await context.UserTypes
                .Include(p=>p.AreasPermits)
                .Include(p=>p.CompaniesPermits)
                .Include(p=>p.ContactsPermits)
                .Include(p=>p.DefectsPermits)
                .Include(p=>p.ModelsPermits)
                .Include(p=>p.NgTicketsPermits)
                .Include(p=>p.PartPermits)
                .Include(p=>p.PirPermits)
                .Include(p=>p._8DPermits)
                .Include(p=>p.PlantsPermits)
                .Include(p=>p.SupplierPermits)
                .Include(p=>p.UsersPermits)
                .Include(p=>p.UserTypesPermits)
                .Include(p=>p.AlertTimePermits)
                .Include(p=>p.LocationPermits)
                .Include(p=>p.PirExtras)
                .Include(p=>p.PartStatusExtras)
                .Include(p=>p.NgTicketsExtras)
                .Include(p=>p.ReportPermits)
                .Include(p=>p.GroupPermits)
                .FirstOrDefaultAsync(x => x.UserTypeID == id);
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
            //context.Entry(type).State = EntityState.Modified;
            context.UserTypes.Update(type);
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

        //endpoint para obtener los tipos de usuarios alternativos de un usuario por ID
        [HttpGet("GetAlternativeUserTypes/{id}")]
        public async Task<ActionResult<List<GetUsersTypeDto>>> GetAlternativeUsersTypeByUsersId(int id)
        {
            var listOfAlternativeUsersTypes = new List<GetUsersTypeDto>();
            try
            {
                // Retrieve the user and their alternative user types
                var user = await context.Users.Include(p => p.AlternativeUsersTypes).FirstOrDefaultAsync(p => p.UserID == id);

                if (user == null || user.AlternativeUsersTypes == null)
                {
                    return NotFound(new UserNotFoundDto { Message = "User not found or has no alternative types." });
                }

                foreach (var item in user.AlternativeUsersTypes)
                {
                    var userType = await context.UserTypes.FirstOrDefaultAsync(p => p.UserTypeID == item.UserTypeID);
                    if (userType != null)
                    {
                        listOfAlternativeUsersTypes.Add(new GetUsersTypeDto
                        {
                            UserTypeID = userType.UserTypeID,
                            Description = userType.Description,
                            WhenCanPirsBeSeen = userType.WhenCanPirsBeSeen,
                            Position = userType.Position,
                            RelationID = userType.RelationID,
                            isPermited = userType.isPermited,
                            IsActive = userType.IsActive
                        });
                    }
                }

                return Ok(listOfAlternativeUsersTypes);
            }
            catch (Exception ex)
            {
                return BadRequest(new UserNotFoundDto { Message = "Error retrieving alternative user types: " + ex.Message });
            }
        }
    }
}
