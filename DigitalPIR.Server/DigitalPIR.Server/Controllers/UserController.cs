using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.DTOs.UserNotFound;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NuGet.Protocol.Core.Types;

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
            return await context.Users.Include(c=>c.UserType).Include(c => c.Superiror).Where(p=>p.IsActive == true).OrderByDescending(u => u.UserID)
                .Select(s=>new Users
                {
                    UserID = s.UserID, ID = s.ID, DisplayName = s.DisplayName, Email = s.Email, PhoneNumber = s.PhoneNumber,
                    UserPrincipalName = s.UserPrincipalName, JobTitle = s.JobTitle, UserType = s.UserType, UserTypeID = s.UserTypeID,
                    Superiror = s.Superiror != null? new Users { UserID = s.Superiror.UserID, DisplayName=s.Superiror.DisplayName }:null, IsActive = true
                }).ToListAsync();
        }

        [HttpGet("GetUsersByPosition/{position}")]
        public async Task<ActionResult<List<Users>>> GetUsersByPosition(int position)
        {
            return await context.Users.Include(c => c.UserType).Where(p => p.IsActive == true && p.UserType.Position == position).OrderByDescending(u => u.UserID)
                .Select(s => new Users
                {
                    UserID = s.UserID,
                    ID = s.ID,
                    DisplayName = s.DisplayName,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    UserPrincipalName = s.UserPrincipalName,
                    JobTitle = s.JobTitle,
                    UserType = s.UserType,
                    UserTypeID = s.UserTypeID,
                    IsActive = true
                }).ToListAsync();
        }

        [HttpGet("GetGenerals")]
        public async Task<ActionResult<List<Users>>> GetGenerals()
        {
            return await context.Users.Include(c => c.UserType).ThenInclude(u => u.PirExtras).Include(c => c.Superiror).Where(p => p.UserType.PirExtras.CanReviewStaffRejection == true && p.IsActive == true).OrderByDescending(u => u.UserID)
                .Select(s => new Users
                {
                    UserID = s.UserID,
                    ID = s.ID,
                    DisplayName = s.DisplayName,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    UserPrincipalName = s.UserPrincipalName,
                    JobTitle = s.JobTitle,
                    UserType = s.UserType,
                    UserTypeID = s.UserTypeID,
                    IsActive = true
                }).ToListAsync();
        }

        [HttpGet("GetInactiveUsers")]
        public async Task<ActionResult<List<Users>>> GetInactiveUsers()
        {
            return await context.Users.Include(c => c.UserType).Include(c => c.Superiror).Where(p => p.IsActive == false).OrderByDescending(u => u.UserID)
                .Select(s => new Users
                {
                    UserID = s.UserID,
                    ID = s.ID,
                    DisplayName = s.DisplayName,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    UserPrincipalName = s.UserPrincipalName,
                    JobTitle = s.JobTitle,
                    UserType = s.UserType,
                    UserTypeID = s.UserTypeID,
                    IsActive = true
                }).ToListAsync();
        }

        [HttpGet("GetforNG")]
        public async Task<ActionResult<List<Users>>> GetforNG(string? search)
        {
            if (search == null)
                return NotFound();

            return await context.Users.Include(c => c.UserType)
                .Where(p => p.DisplayName.IndexOf(search) > -1)
                .Where(p => p.UserType.NgTicketsExtras.CanAnalyzeNgTickets).Where(p => p.IsActive == true)
                .Select(s => new Users
                {
                    UserID = s.UserID,
                    DisplayName = s.DisplayName,
                    Email = s.Email,
                    JobTitle = s.JobTitle
                })
                .ToListAsync();

            //return await context.Users.ToListAsync();
        }

        [HttpGet("CreatePirs")]
        public async Task<ActionResult<List<Users>>> GetSpecifics()
        {
            return await context.Users.Include(c => c.UserType)
                .Where(p=>p.UserType.PirPermits.Create).Where(p=>p.IsActive==true)
                .Select(s=>new Users
                {
                    UserID = s.UserID,
                    DisplayName = s.DisplayName,
                    Email = s.Email
                })
                .ToListAsync();

            //return await context.Users.ToListAsync();
        }

        [HttpGet("{id}", Name = "GetUser")]
        public async Task<ActionResult<Users>> GetUser(Guid id)
        {
            var user = await context.Users.Include(p => p.UserType)
                .ThenInclude(p => p.AreasPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.CompaniesPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.ContactsPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.DefectsPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.ModelsPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.NgTicketsPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.PartPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.PirPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.PlantsPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.SupplierPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.UsersPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.UserTypesPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.AlertTimePermits)
                .Include(p=>p.UserType).ThenInclude(p => p.LocationPermits)
                .Include(p=>p.UserType).ThenInclude(p => p.PirExtras)
                .Include(p=>p.UserType).ThenInclude(p => p.NgTicketsExtras)
                .Include(p=>p.UserType).ThenInclude(p => p.PartStatusExtras)
                .Include(p => p.UserType).ThenInclude(p => p._8DPermits)
                .Include(p => p.UserType).ThenInclude(p => p.GroupPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ReportPermits)
                .FirstOrDefaultAsync(x => x.ID == id);
            return user;
        }

        [HttpGet("ByObjectId")]
        public async Task<ActionResult<Users>> GetUserByObject(string ObjectId, bool collections = false)
        {

            var userEntity = await context.Users.Where(p => p.UserPrincipalName!.ToLower() == ObjectId.ToLower())
                .Include(p => p.UserType)
                .ThenInclude(p => p.AreasPermits)
                .Include(p => p.UserType).ThenInclude(p => p.CompaniesPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ContactsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.DefectsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ModelsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.NgTicketsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PartPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PirPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PlantsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.SupplierPermits)
                .Include(p => p.UserType).ThenInclude(p => p.UsersPermits)
                .Include(p => p.UserType).ThenInclude(p => p.UserTypesPermits)
                .Include(p => p.UserType).ThenInclude(p => p.AlertTimePermits)
                .Include(p => p.UserType).ThenInclude(p => p.LocationPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PirExtras)
                .Include(p => p.UserType).ThenInclude(p => p.NgTicketsExtras)
                .Include(p => p.UserType).ThenInclude(p => p.PartStatusExtras)
                .Include(p => p.UserType).ThenInclude(p => p._8DPermits)
                .Include(p => p.UserType).ThenInclude(p => p.GroupPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ReportPermits)
                .FirstOrDefaultAsync();

            if (collections)
            {
                if (userEntity != null)
                {
                    return Ok(mapper.Map<Users>(userEntity));

                }

                return NotFound();
            }
            else
            {
                if (userEntity != null)
                {
                    return Ok(mapper.Map<Users>(userEntity));
                }
                return NotFound();
            }
        }

        [HttpGet("/UserID/{BddId}")]
        public async Task<ActionResult<Users>> GetUserByBddID(int BddId)
        {
            var user = await context.Users.Include(p => p.UserType)
                .ThenInclude(p => p.AreasPermits)
                .Include(p => p.UserType).ThenInclude(p => p.CompaniesPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ContactsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.DefectsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ModelsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.NgTicketsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PartPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PirPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PlantsPermits)
                .Include(p => p.UserType).ThenInclude(p => p.SupplierPermits)
                .Include(p => p.UserType).ThenInclude(p => p.UsersPermits)
                .Include(p => p.UserType).ThenInclude(p => p.UserTypesPermits)
                .Include(p => p.UserType).ThenInclude(p => p.AlertTimePermits)
                .Include(p => p.UserType).ThenInclude(p => p.LocationPermits)
                .Include(p => p.UserType).ThenInclude(p => p.PirExtras)
                .Include(p => p.UserType).ThenInclude(p => p.NgTicketsExtras)
                .Include(p => p.UserType).ThenInclude(p => p.PartStatusExtras)
                .Include(p => p.UserType).ThenInclude(p => p._8DPermits)
                .Include(p => p.UserType).ThenInclude(p => p.GroupPermits)
                .Include(p => p.UserType).ThenInclude(p => p.ReportPermits)
                .FirstOrDefaultAsync(x => x.UserID == BddId);
            return user;
        }

        [HttpPost]
        public async Task<ActionResult<Users>> PostUser(UserDto user)
        {
            var type = await context.UserTypes.FindAsync(user.UserTypeID);

            if (type == null)
                return NotFound();

            if (user.UserPrincipalName != null && context.Users.Any(u => u.UserPrincipalName.Trim() == user.UserPrincipalName.Trim()))
                return Conflict(new { message = $"A user {user.UserPrincipalName.Split('@').First()} Inspect Name already exists." });
            else if(user.ID != null && context.Users.Any(u => u.ID == user.ID && u.ID!=Guid.Empty))
                    return Conflict(new { message = $"A user with the {user.ID} Azure ID already exists." });

            var _user = new Users
            {
                DisplayName= user.DisplayName,
                ID = user.ID,
                JobTitle = user.JobTitle,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                UserPrincipalName = user.UserPrincipalName,
                Superiror = context.Users.FirstOrDefault(p=>p.UserID==user.Superior),
                UserType = type,
                IsActive = user.IsActive
            };

            if (_user.UserPrincipalName == null)
                _user.UserPrincipalName = string.Empty;

            _user.IsActive = type.IsActive;
            //_user.UserType = type;

            try
            {
                context.Users.Add(_user);
                await context.SaveChangesAsync();

                //crear las relaciones de los tipos alternativos
                if (user.AlternativeUserTypeList != null && user.AlternativeUserTypeList.Count > 0)
                {
                    foreach (var item in user.AlternativeUserTypeList)
                    {
                        var relation = new RelationUsersUsersType
                        {
                            UserID = _user.UserID,
                            UserTypeID = item
                        };
                        context.RelationUsersUsersTypes.Add(relation);
                    }
                    await context.SaveChangesAsync();
                }
                return CreatedAtRoute("GetUser", new { id = _user.UserID }, _user);


            }
            catch (Exception ex)
            {
                return BadRequest("Error saving the user: " + ex.Message);
            }
        }

        [HttpPut]
        public async Task<Users?> Put(UserDto user)
        {
            var type = await context.UserTypes.FindAsync(user.UserTypeID);
            var trueUser = await context.Users.FirstOrDefaultAsync(p=>p.UserID == user.UserID);

            trueUser.UserPrincipalName = user.UserPrincipalName;
            trueUser.DisplayName = user.DisplayName;
            trueUser.ID = user.ID;
            trueUser.JobTitle = user.JobTitle;
            trueUser.Email = user.Email;
            trueUser.PhoneNumber = user.PhoneNumber;
            trueUser.UserType = type;
            trueUser.IsActive = user.IsActive;

            if(user.Superior != null)
                trueUser.Superiror = context.Users.FirstOrDefault(p=>p.UserID == user.Superior);

            context.Entry(trueUser).State = EntityState.Modified;

            //ACTUALIZAMOS LOS NUEVOS TIPOS DE USUARIO ALTERNATIVOS
            //eliminar las relaciones de los tipos alternativos
            var relations = context.RelationUsersUsersTypes.Where(p => p.UserID == user.UserID).ToList();
            if (relations != null && relations.Count > 0)
            {
                context.RelationUsersUsersTypes.RemoveRange(relations);
            }
            //crear las relaciones de los tipos alternativos
            if (user.AlternativeUserTypeList != null && user.AlternativeUserTypeList.Count > 0)
            {
                foreach (var item in user.AlternativeUserTypeList)
                {
                    var relation = new RelationUsersUsersType
                    {
                        UserID = trueUser.UserID,
                        UserTypeID = item
                    };
                    context.RelationUsersUsersTypes.Add(relation);
                }
            }
            await context.SaveChangesAsync();
            return (Users)new CreatedAtRouteResult("GetUser", new { id = trueUser.UserID }, trueUser).Value;
        }

        [HttpPatch]
        public async Task<ActionResult> Patch([FromBody]List<UserItem> value)
        {
			if (value != null)
			{
				if (!ModelState.IsValid)
				{
					return BadRequest(ModelState);
				}

				foreach (var item in value)
                {
                    var user = await context.Users.FirstOrDefaultAsync(p => p.UserID == item.userid);
                    user.Superiror = await context.Users.FirstOrDefaultAsync(p => p.UserID == item.superid);

                    context.Entry(user).State = EntityState.Modified;
                }

				await context.SaveChangesAsync();

				return Ok();
			}
			else
			{
				return BadRequest(ModelState);
			}
		}

        [HttpDelete("ReactivateUser/{id}")]
        public async Task<ActionResult> ReactivateUser(int id)
        {
            var item = await context.Users.FirstOrDefaultAsync(p => p.UserID == id);

            item.IsActive = true;
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.Users.FirstOrDefaultAsync(p => p.UserID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("Remove/{id}")]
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


        //endpoint para obtener los usuarios por relationId
        [HttpGet("GetUsersBySupplierId/{relationId}")]
        public async Task<ActionResult<List<Users>>> GetUsersByRelationId(int relationId)
        {
            List<Users> users = new List<Users>();
            try
            {
                //checamos en que relaciones en UsersUsersType estan relacionadas con relationId y position=4 para filtrar a los usuarios
                var relationUsers = await context.RelationUsersUsersTypes.Include(u=>u.UserType).
                    Where(u=>u.UserType.Position==4 && u.UserType.RelationID == relationId).
                    Select(u => u.UserID).ToListAsync();
                if(relationUsers!=null || relationUsers.Count > 0)
                {
                    //agregamos a los usuarios que tengan su usertype principal (usertype) con el mismo relationID y position=4 y que sean diferentes de los que encontramos
                    var usersPrincipalUserType = await context.Users
                        .Include(u => u.UserType)
                        .Where(u => u.UserType.Position == 4 && u.UserType.RelationID == relationId && !relationUsers.Contains(u.UserID))
                        .ToListAsync();
                    if (usersPrincipalUserType != null && usersPrincipalUserType.Count > 0)
                    {
                        users.AddRange(usersPrincipalUserType);
                        foreach (var item in relationUsers)
                        {
                            var user = await context.Users.Include(u => u.UserType).FirstOrDefaultAsync(u => u.UserID == item);
                            if (user != null)
                            {
                                users.Add(user);
                            }
                        }
                    }
                    else
                    {
                        //si no hay usuarios con el relationId y position=4, buscamos los usuarios que tengan su usertype alternativo con el mismo relationID y position=4
                        foreach (var item in relationUsers)
                        {
                            var user = await context.Users.Include(u => u.UserType).FirstOrDefaultAsync(u => u.UserID == item);
                            if (user != null)
                            {
                                users.Add(user);
                            }
                        }
                       
                    }
                }
                else // si no hay relaciones de usuarios con el relationId, buscamos los usuarios que tengan su usertype principal con el mismo relationID y position=4
                {
                    var usersPrincipalUserType = await context.Users
                        .Include(u => u.UserType)
                        .Where(u => u.UserType.Position == 4 && u.UserType.RelationID == relationId && !relationUsers.Contains(u.UserID))
                        .ToListAsync();

                    if (usersPrincipalUserType != null && usersPrincipalUserType.Count > 0)
                    {
                        users.AddRange(usersPrincipalUserType);
                    }
                }
                return Ok(users);

            }
            catch(Exception ex)
            {
                return BadRequest(new UserNotFoundDto { Message = "Error retrieving users by relation ID: " + ex.Message });
            }
        }

    }

	public class UserItem
	{
		public int userid { get; init; }
		public int? superid { get; init; }
    }
    public class UserNotFoundDto
    {
        public string Message{ get; set;  }
    }

}
