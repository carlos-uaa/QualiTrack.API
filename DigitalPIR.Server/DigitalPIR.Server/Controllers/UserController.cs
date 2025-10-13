using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.DTOs.UserNotFound;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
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

        // Paginacion de usuarios
        //[HttpGet]
        //public async Task<ActionResult<List<Users>>> GetUsers(int page =1, int pageSize =30)
        //{
        //    var usuariosQuery = context.Users.Include(c=>c.UserType).Include(c => c.Superiror).Where(p=>p.IsActive == true)
        //        .OrderByDescending(u => u.UserID)
        //        .Select(s=>new Users
        //        {
        //            UserID = s.UserID,
        //            ID = s.ID,
        //            DisplayName = s.DisplayName,
        //            Email = s.Email, 
        //            PhoneNumber = s.PhoneNumber,
        //            UserPrincipalName = s.UserPrincipalName,
        //            JobTitle = s.JobTitle,
        //            UserType = s.UserType,
        //            UserTypeID = s.UserTypeID,
        //            Superiror = s.Superiror != null? new Users { UserID = s.Superiror.UserID, DisplayName=s.Superiror.DisplayName }:null, IsActive = true
        //        });
        //    var pagedResult = await usuariosQuery
        //            .Skip((page - 1) * pageSize)
        //            .Take(pageSize)
        //            .ToListAsync();

        //    return Ok(pagedResult);
        //}

        [HttpGet]
        public async Task<ActionResult<List<Users>>> GetUsers()
        {
            return await context.Users.Include(c => c.UserType).Include(c => c.Superiror).Where(p => p.IsActive == true).OrderByDescending(u => u.UserID)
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
                    Superiror = s.Superiror != null ? new Users { UserID = s.Superiror.UserID, DisplayName = s.Superiror.DisplayName } : null,
                    IsActive = true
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
            if (user != null)
            {
                //obtenemos los permisos combinados de los tipos de usuario alternativos
                var userPermits = await GetUserPermitsAllInOne(user);
                if (userPermits != null && userPermits.Success == true)
                {
                    return userPermits.Data;
                }
                //return Ok(mapper.Map<Users>(userEntity));

            }

            return NotFound();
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
                    //obtenemos los permisos combinados de los tipos de usuario alternativos
                    var userPermits = await GetUserPermitsAllInOne(userEntity);
                    if(userPermits != null && userPermits.Success == true)
                    {
                        return userPermits.Data;
                    }
                    //return Ok(mapper.Map<Users>(userEntity));

                }

                return NotFound();
            }
            else
            {
                if (userEntity != null)
                {
                    //obtenemos los permisos combinados de los tipos de usuario alternativos
                    var userPermits = await GetUserPermitsAllInOne(userEntity);
                    if (userPermits != null && userPermits.Success == true)
                    {
                        return userPermits.Data;
                    }
                    //return Ok(mapper.Map<Users>(userEntity));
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


        /// <summary>
        /// Obtiene los permisos combinados de los tipos de usuario alternativos para un usuario.
        /// </summary>
        /// <param name="userEntity"></param>
        /// <returns></returns>
        private async Task<ServiceResponse<Users>> GetUserPermitsAllInOne(Users userEntity)
        {
            var response = new ServiceResponse<Users>();
            var alternativeUserUsersTypes = new List<RelationUsersUsersType>();
            try
            {


                //obtenemos los tipos de usuario alternativos
                if (userEntity != null)
                {
                    alternativeUserUsersTypes = await context.RelationUsersUsersTypes
                   .Where(p => p.UserID == userEntity.UserID)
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
                   .ToListAsync();
                }
                if (alternativeUserUsersTypes.Count > 0)
                {
                    //tambien agregamos los usertypes alternativos al userEntity
                    userEntity.AlternativeUsersTypes = alternativeUserUsersTypes;
                    foreach (var item in alternativeUserUsersTypes)
                    {
                        //por cada usertype alternativo combinamos cada uno de los permisos del usertype principal si ese permiso ya se tiene habilitado (es decir en true) se queda igual si no se agrega lo que tenga el alternativo

                        //si no existe el permiso primero se le creara y luego se le asignara lo que tenga en el primer usertype alternativo si es que lo tiene

                        //areasPermits
                        if (userEntity.UserType.AreasPermits != null)
                        {
                            if (item.UserType.AreasPermits != null)
                            {
                                userEntity.UserType.AreasPermits.View = userEntity.UserType.AreasPermits.View || item.UserType.AreasPermits.View;
                                userEntity.UserType.AreasPermits.Create = userEntity.UserType.AreasPermits.Create || item.UserType.AreasPermits.Create;
                                userEntity.UserType.AreasPermits.Update = userEntity.UserType.AreasPermits.Update || item.UserType.AreasPermits.Update;
                                userEntity.UserType.AreasPermits.Deactivate = userEntity.UserType.AreasPermits.Deactivate || item.UserType.AreasPermits.Deactivate;
                                userEntity.UserType.AreasPermits.Delete = userEntity.UserType.AreasPermits.Delete || item.UserType.AreasPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.AreasPermits = new Permits();
                            if (item.UserType.AreasPermits != null)
                            {
                                userEntity.UserType.AreasPermits.PermitID = item.UserType.AreasPermits.PermitID;
                                userEntity.UserType.AreasPermits.View = item.UserType.AreasPermits.View;
                                userEntity.UserType.AreasPermits.Create = item.UserType.AreasPermits.Create;
                                userEntity.UserType.AreasPermits.Update = item.UserType.AreasPermits.Update;
                                userEntity.UserType.AreasPermits.Deactivate = item.UserType.AreasPermits.Deactivate;
                                userEntity.UserType.AreasPermits.Delete = item.UserType.AreasPermits.Delete;
                            }
                        }

                        //companiesPermits
                        if (userEntity.UserType.CompaniesPermits == null)
                        {
                            userEntity.UserType.CompaniesPermits = new Permits();
                            if (item.UserType.CompaniesPermits != null)
                            {
                                userEntity.UserType.CompaniesPermits.PermitID = item.UserType.CompaniesPermits.PermitID;
                                userEntity.UserType.CompaniesPermits.View = item.UserType.CompaniesPermits.View;
                                userEntity.UserType.CompaniesPermits.Create = item.UserType.CompaniesPermits.Create;
                                userEntity.UserType.CompaniesPermits.Update = item.UserType.CompaniesPermits.Update;
                                userEntity.UserType.CompaniesPermits.Deactivate = item.UserType.CompaniesPermits.Deactivate;
                                userEntity.UserType.CompaniesPermits.Delete = item.UserType.CompaniesPermits.Delete;
                            }

                        }
                        else
                        {
                            if (item.UserType.CompaniesPermits != null)
                            {
                                userEntity.UserType.CompaniesPermits.View = userEntity.UserType.CompaniesPermits.View || item.UserType.CompaniesPermits.View;
                                userEntity.UserType.CompaniesPermits.Create = userEntity.UserType.CompaniesPermits.Create || item.UserType.CompaniesPermits.Create;
                                userEntity.UserType.CompaniesPermits.Update = userEntity.UserType.CompaniesPermits.Update || item.UserType.CompaniesPermits.Update;
                                userEntity.UserType.CompaniesPermits.Deactivate = userEntity.UserType.CompaniesPermits.Deactivate || item.UserType.CompaniesPermits.Deactivate;
                                userEntity.UserType.CompaniesPermits.Delete = userEntity.UserType.CompaniesPermits.Delete || item.UserType.CompaniesPermits.Delete;
                            }
                        }
                        //contactsPermits
                        if (userEntity.UserType.ContactsPermits != null)
                        {
                            if (item.UserType.ContactsPermits != null)
                            {
                                userEntity.UserType.ContactsPermits.View = userEntity.UserType.ContactsPermits.View || item.UserType.ContactsPermits.View;
                                userEntity.UserType.ContactsPermits.Create = userEntity.UserType.ContactsPermits.Create || item.UserType.ContactsPermits.Create;
                                userEntity.UserType.ContactsPermits.Update = userEntity.UserType.ContactsPermits.Update || item.UserType.ContactsPermits.Update;
                                userEntity.UserType.ContactsPermits.Deactivate = userEntity.UserType.ContactsPermits.Deactivate || item.UserType.ContactsPermits.Deactivate;
                                userEntity.UserType.ContactsPermits.Delete = userEntity.UserType.ContactsPermits.Delete || item.UserType.ContactsPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.ContactsPermits = new Permits();
                            if (item.UserType.ContactsPermits != null)
                            {
                                userEntity.UserType.ContactsPermits.PermitID = item.UserType.ContactsPermits.PermitID;
                                userEntity.UserType.ContactsPermits.View = item.UserType.ContactsPermits.View;
                                userEntity.UserType.ContactsPermits.Create = item.UserType.ContactsPermits.Create;
                                userEntity.UserType.ContactsPermits.Update = item.UserType.ContactsPermits.Update;
                                userEntity.UserType.ContactsPermits.Deactivate = item.UserType.ContactsPermits.Deactivate;
                                userEntity.UserType.ContactsPermits.Delete = item.UserType.ContactsPermits.Delete;
                            }
                        }

                        //defectsPermits
                        if (userEntity.UserType.DefectsPermits != null)
                        {
                            if (item.UserType.DefectsPermits != null)
                            {
                                userEntity.UserType.DefectsPermits.View = userEntity.UserType.DefectsPermits.View || item.UserType.DefectsPermits.View;
                                userEntity.UserType.DefectsPermits.Create = userEntity.UserType.DefectsPermits.Create || item.UserType.DefectsPermits.Create;
                                userEntity.UserType.DefectsPermits.Update = userEntity.UserType.DefectsPermits.Update || item.UserType.DefectsPermits.Update;
                                userEntity.UserType.DefectsPermits.Deactivate = userEntity.UserType.DefectsPermits.Deactivate || item.UserType.DefectsPermits.Deactivate;
                                userEntity.UserType.DefectsPermits.Delete = userEntity.UserType.DefectsPermits.Delete || item.UserType.DefectsPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.DefectsPermits = new Permits();
                            if (item.UserType.DefectsPermits != null)
                            {
                                userEntity.UserType.DefectsPermits.PermitID = item.UserType.DefectsPermits.PermitID;
                                userEntity.UserType.DefectsPermits.View = item.UserType.DefectsPermits.View;
                                userEntity.UserType.DefectsPermits.Create = item.UserType.DefectsPermits.Create;
                                userEntity.UserType.DefectsPermits.Update = item.UserType.DefectsPermits.Update;
                                userEntity.UserType.DefectsPermits.Deactivate = item.UserType.DefectsPermits.Deactivate;
                                userEntity.UserType.DefectsPermits.Delete = item.UserType.DefectsPermits.Delete;
                            }
                        }

                        //modelsPermits
                        if (userEntity.UserType.ModelsPermits != null)
                        {
                            if (item.UserType.ModelsPermits != null)
                            {
                                userEntity.UserType.ModelsPermits.View = userEntity.UserType.ModelsPermits.View || item.UserType.ModelsPermits.View;
                                userEntity.UserType.ModelsPermits.Create = userEntity.UserType.ModelsPermits.Create || item.UserType.ModelsPermits.Create;
                                userEntity.UserType.ModelsPermits.Update = userEntity.UserType.ModelsPermits.Update || item.UserType.ModelsPermits.Update;
                                userEntity.UserType.ModelsPermits.Deactivate = userEntity.UserType.ModelsPermits.Deactivate || item.UserType.ModelsPermits.Deactivate;
                                userEntity.UserType.ModelsPermits.Delete = userEntity.UserType.ModelsPermits.Delete || item.UserType.ModelsPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.ModelsPermits = new Permits();
                            if (item.UserType.ModelsPermits != null)
                            {
                                userEntity.UserType.ModelsPermits.PermitID = item.UserType.ModelsPermits.PermitID;
                                userEntity.UserType.ModelsPermits.View = item.UserType.ModelsPermits.View;
                                userEntity.UserType.ModelsPermits.Create = item.UserType.ModelsPermits.Create;
                                userEntity.UserType.ModelsPermits.Update = item.UserType.ModelsPermits.Update;
                                userEntity.UserType.ModelsPermits.Deactivate = item.UserType.ModelsPermits.Deactivate;
                                userEntity.UserType.ModelsPermits.Delete = item.UserType.ModelsPermits.Delete;
                            }
                        }

                        //ngTicketsPermits
                        if (userEntity.UserType.NgTicketsPermits != null)
                        {
                            if (item.UserType.NgTicketsPermits != null)
                            {
                                userEntity.UserType.NgTicketsPermits.View = userEntity.UserType.NgTicketsPermits.View || item.UserType.NgTicketsPermits.View;
                                userEntity.UserType.NgTicketsPermits.Create = userEntity.UserType.NgTicketsPermits.Create || item.UserType.NgTicketsPermits.Create;
                                userEntity.UserType.NgTicketsPermits.Update = userEntity.UserType.NgTicketsPermits.Update || item.UserType.NgTicketsPermits.Update;
                                userEntity.UserType.NgTicketsPermits.Deactivate = userEntity.UserType.NgTicketsPermits.Deactivate || item.UserType.NgTicketsPermits.Deactivate;
                                userEntity.UserType.NgTicketsPermits.Delete = userEntity.UserType.NgTicketsPermits.Delete || item.UserType.NgTicketsPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.NgTicketsPermits = new Permits();
                            if (item.UserType.NgTicketsPermits != null)
                            {
                                userEntity.UserType.NgTicketsPermits.PermitID = item.UserType.NgTicketsPermits.PermitID;
                                userEntity.UserType.NgTicketsPermits.View = item.UserType.NgTicketsPermits.View;
                                userEntity.UserType.NgTicketsPermits.Create = item.UserType.NgTicketsPermits.Create;
                                userEntity.UserType.NgTicketsPermits.Update = item.UserType.NgTicketsPermits.Update;
                                userEntity.UserType.NgTicketsPermits.Deactivate = item.UserType.NgTicketsPermits.Deactivate;
                                userEntity.UserType.NgTicketsPermits.Delete = item.UserType.NgTicketsPermits.Delete;
                            }
                        }

                        //partPermits
                        if (userEntity.UserType.PartPermits != null)
                        {
                            if (item.UserType.PartPermits != null)
                            {
                                userEntity.UserType.PartPermits.View = userEntity.UserType.PartPermits.View || item.UserType.PartPermits.View;
                                userEntity.UserType.PartPermits.Create = userEntity.UserType.PartPermits.Create || item.UserType.PartPermits.Create;
                                userEntity.UserType.PartPermits.Update = userEntity.UserType.PartPermits.Update || item.UserType.PartPermits.Update;
                                userEntity.UserType.PartPermits.Deactivate = userEntity.UserType.PartPermits.Deactivate || item.UserType.PartPermits.Deactivate;
                                userEntity.UserType.PartPermits.Delete = userEntity.UserType.PartPermits.Delete || item.UserType.PartPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.PartPermits = new Permits();
                            if (item.UserType.PartPermits != null)
                            {
                                userEntity.UserType.PartPermits.PermitID = item.UserType.PartPermits.PermitID;
                                userEntity.UserType.PartPermits.View = item.UserType.PartPermits.View;
                                userEntity.UserType.PartPermits.Create = item.UserType.PartPermits.Create;
                                userEntity.UserType.PartPermits.Update = item.UserType.PartPermits.Update;
                                userEntity.UserType.PartPermits.Deactivate = item.UserType.PartPermits.Deactivate;
                                userEntity.UserType.PartPermits.Delete = item.UserType.PartPermits.Delete;
                            }
                        }

                        //pirPermits
                        if (userEntity.UserType.PirPermits != null)
                        {
                            if (item.UserType.PirPermits != null)
                            {
                                userEntity.UserType.PirPermits.View = userEntity.UserType.PirPermits.View || item.UserType.PirPermits.View;
                                userEntity.UserType.PirPermits.Create = userEntity.UserType.PirPermits.Create || item.UserType.PirPermits.Create;
                                userEntity.UserType.PirPermits.Update = userEntity.UserType.PirPermits.Update || item.UserType.PirPermits.Update;
                                userEntity.UserType.PirPermits.Deactivate = userEntity.UserType.PirPermits.Deactivate || item.UserType.PirPermits.Deactivate;
                                userEntity.UserType.PirPermits.Delete = userEntity.UserType.PirPermits.Delete || item.UserType.PirPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.PirPermits = new Permits();
                            if (item.UserType.PirPermits != null)
                            {
                                userEntity.UserType.PirPermits.PermitID = item.UserType.PirPermits.PermitID;
                                userEntity.UserType.PirPermits.View = item.UserType.PirPermits.View;
                                userEntity.UserType.PirPermits.Create = item.UserType.PirPermits.Create;
                                userEntity.UserType.PirPermits.Update = item.UserType.PirPermits.Update;
                                userEntity.UserType.PirPermits.Deactivate = item.UserType.PirPermits.Deactivate;
                                userEntity.UserType.PirPermits.Delete = item.UserType.PirPermits.Delete;
                            }
                        }

                        //plantsPermits
                        if (userEntity.UserType.PlantsPermits != null)
                        {
                            if (item.UserType.PlantsPermits != null)
                            {
                                userEntity.UserType.PlantsPermits.View = userEntity.UserType.PlantsPermits.View || item.UserType.PlantsPermits.View;
                                userEntity.UserType.PlantsPermits.Create = userEntity.UserType.PlantsPermits.Create || item.UserType.PlantsPermits.Create;
                                userEntity.UserType.PlantsPermits.Update = userEntity.UserType.PlantsPermits.Update || item.UserType.PlantsPermits.Update;
                                userEntity.UserType.PlantsPermits.Deactivate = userEntity.UserType.PlantsPermits.Deactivate || item.UserType.PlantsPermits.Deactivate;
                                userEntity.UserType.PlantsPermits.Delete = userEntity.UserType.PlantsPermits.Delete || item.UserType.PlantsPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.PlantsPermits = new Permits();
                            if (item.UserType.PlantsPermits != null)
                            {
                                userEntity.UserType.PlantsPermits.PermitID = item.UserType.PlantsPermits.PermitID;
                                userEntity.UserType.PlantsPermits.View = item.UserType.PlantsPermits.View;
                                userEntity.UserType.PlantsPermits.Create = item.UserType.PlantsPermits.Create;
                                userEntity.UserType.PlantsPermits.Update = item.UserType.PlantsPermits.Update;
                                userEntity.UserType.PlantsPermits.Deactivate = item.UserType.PlantsPermits.Deactivate;
                                userEntity.UserType.PlantsPermits.Delete = item.UserType.PlantsPermits.Delete;
                            }
                        }

                        //supplierPermits
                        if (userEntity.UserType.SupplierPermits != null)
                        {
                            if (item.UserType.SupplierPermits != null)
                            {
                                userEntity.UserType.SupplierPermits.View = userEntity.UserType.SupplierPermits.View || item.UserType.SupplierPermits.View;
                                userEntity.UserType.SupplierPermits.Create = userEntity.UserType.SupplierPermits.Create || item.UserType.SupplierPermits.Create;
                                userEntity.UserType.SupplierPermits.Update = userEntity.UserType.SupplierPermits.Update || item.UserType.SupplierPermits.Update;
                                userEntity.UserType.SupplierPermits.Deactivate = userEntity.UserType.SupplierPermits.Deactivate || item.UserType.SupplierPermits.Deactivate;
                                userEntity.UserType.SupplierPermits.Delete = userEntity.UserType.SupplierPermits.Delete || item.UserType.SupplierPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.SupplierPermits = new Permits();
                            if (item.UserType.SupplierPermits != null)
                            {
                                userEntity.UserType.SupplierPermits.PermitID = item.UserType.SupplierPermits.PermitID;
                                userEntity.UserType.SupplierPermits.View = item.UserType.SupplierPermits.View;
                                userEntity.UserType.SupplierPermits.Create = item.UserType.SupplierPermits.Create;
                                userEntity.UserType.SupplierPermits.Update = item.UserType.SupplierPermits.Update;
                                userEntity.UserType.SupplierPermits.Deactivate = item.UserType.SupplierPermits.Deactivate;
                                userEntity.UserType.SupplierPermits.Delete = item.UserType.SupplierPermits.Delete;
                            }
                        }

                        //usersPermits
                        if (userEntity.UserType.UsersPermits != null)
                        {
                            if (item.UserType.UsersPermits != null)
                            {
                                userEntity.UserType.UsersPermits.View = userEntity.UserType.UsersPermits.View || item.UserType.UsersPermits.View;
                                userEntity.UserType.UsersPermits.Create = userEntity.UserType.UsersPermits.Create || item.UserType.UsersPermits.Create;
                                userEntity.UserType.UsersPermits.Update = userEntity.UserType.UsersPermits.Update || item.UserType.UsersPermits.Update;
                                userEntity.UserType.UsersPermits.Deactivate = userEntity.UserType.UsersPermits.Deactivate || item.UserType.UsersPermits.Deactivate;
                                userEntity.UserType.UsersPermits.Delete = userEntity.UserType.UsersPermits.Delete || item.UserType.UsersPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.UsersPermits = new Permits();
                            if (item.UserType.UsersPermits != null)
                            {
                                userEntity.UserType.UsersPermits.PermitID = item.UserType.UsersPermits.PermitID;
                                userEntity.UserType.UsersPermits.View = item.UserType.UsersPermits.View;
                                userEntity.UserType.UsersPermits.Create = item.UserType.UsersPermits.Create;
                                userEntity.UserType.UsersPermits.Update = item.UserType.UsersPermits.Update;
                                userEntity.UserType.UsersPermits.Deactivate = item.UserType.UsersPermits.Deactivate;
                                userEntity.UserType.UsersPermits.Delete = item.UserType.UsersPermits.Delete;
                            }
                        }

                        //userTypesPermits
                        if (userEntity.UserType.UserTypesPermits != null)
                        {
                            if (item.UserType.UserTypesPermits != null)
                            {
                                userEntity.UserType.UserTypesPermits.View = userEntity.UserType.UserTypesPermits.View || item.UserType.UserTypesPermits.View;
                                userEntity.UserType.UserTypesPermits.Create = userEntity.UserType.UserTypesPermits.Create || item.UserType.UserTypesPermits.Create;
                                userEntity.UserType.UserTypesPermits.Update = userEntity.UserType.UserTypesPermits.Update || item.UserType.UserTypesPermits.Update;
                                userEntity.UserType.UserTypesPermits.Deactivate = userEntity.UserType.UserTypesPermits.Deactivate || item.UserType.UserTypesPermits.Deactivate;
                                userEntity.UserType.UserTypesPermits.Delete = userEntity.UserType.UserTypesPermits.Delete || item.UserType.UserTypesPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.UserTypesPermits = new Permits();
                            if (item.UserType.UserTypesPermits != null)
                            {
                                userEntity.UserType.UserTypesPermits.PermitID = item.UserType.UserTypesPermits.PermitID;
                                userEntity.UserType.UserTypesPermits.View = item.UserType.UserTypesPermits.View;
                                userEntity.UserType.UserTypesPermits.Create = item.UserType.UserTypesPermits.Create;
                                userEntity.UserType.UserTypesPermits.Update = item.UserType.UserTypesPermits.Update;
                                userEntity.UserType.UserTypesPermits.Deactivate = item.UserType.UserTypesPermits.Deactivate;
                                userEntity.UserType.UserTypesPermits.Delete = item.UserType.UserTypesPermits.Delete;
                            }
                        }

                        //alertTimePermits
                        if (userEntity.UserType.AlertTimePermits != null)
                        {
                            if (item.UserType.AlertTimePermits != null)
                            {
                                userEntity.UserType.AlertTimePermits.View = userEntity.UserType.AlertTimePermits.View || item.UserType.AlertTimePermits.View;
                                userEntity.UserType.AlertTimePermits.Create = userEntity.UserType.AlertTimePermits.Create || item.UserType.AlertTimePermits.Create;
                                userEntity.UserType.AlertTimePermits.Update = userEntity.UserType.AlertTimePermits.Update || item.UserType.AlertTimePermits.Update;
                                userEntity.UserType.AlertTimePermits.Deactivate = userEntity.UserType.AlertTimePermits.Deactivate || item.UserType.AlertTimePermits.Deactivate;
                                userEntity.UserType.AlertTimePermits.Delete = userEntity.UserType.AlertTimePermits.Delete || item.UserType.AlertTimePermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.AlertTimePermits = new Permits();
                            if (item.UserType.AlertTimePermits != null)
                            {
                                userEntity.UserType.AlertTimePermits.PermitID = item.UserType.AlertTimePermits.PermitID;
                                userEntity.UserType.AlertTimePermits.View = item.UserType.AlertTimePermits.View;
                                userEntity.UserType.AlertTimePermits.Create = item.UserType.AlertTimePermits.Create;
                                userEntity.UserType.AlertTimePermits.Update = item.UserType.AlertTimePermits.Update;
                                userEntity.UserType.AlertTimePermits.Deactivate = item.UserType.AlertTimePermits.Deactivate;
                                userEntity.UserType.AlertTimePermits.Delete = item.UserType.AlertTimePermits.Delete;
                            }
                        }

                        //locationPermits
                        if (userEntity.UserType.LocationPermits != null)
                        {
                            if (item.UserType.LocationPermits != null)
                            {
                                userEntity.UserType.LocationPermits.View = userEntity.UserType.LocationPermits.View || item.UserType.LocationPermits.View;
                                userEntity.UserType.LocationPermits.Create = userEntity.UserType.LocationPermits.Create || item.UserType.LocationPermits.Create;
                                userEntity.UserType.LocationPermits.Update = userEntity.UserType.LocationPermits.Update || item.UserType.LocationPermits.Update;
                                userEntity.UserType.LocationPermits.Deactivate = userEntity.UserType.LocationPermits.Deactivate || item.UserType.LocationPermits.Deactivate;
                                userEntity.UserType.LocationPermits.Delete = userEntity.UserType.LocationPermits.Delete || item.UserType.LocationPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.LocationPermits = new Permits();
                            if (item.UserType.LocationPermits != null)
                            {
                                userEntity.UserType.LocationPermits.PermitID = item.UserType.LocationPermits.PermitID;
                                userEntity.UserType.LocationPermits.View = item.UserType.LocationPermits.View;
                                userEntity.UserType.LocationPermits.Create = item.UserType.LocationPermits.Create;
                                userEntity.UserType.LocationPermits.Update = item.UserType.LocationPermits.Update;
                                userEntity.UserType.LocationPermits.Deactivate = item.UserType.LocationPermits.Deactivate;
                                userEntity.UserType.LocationPermits.Delete = item.UserType.LocationPermits.Delete;
                            }
                        }

                        //pirExtras
                        if (userEntity.UserType.PirExtras != null)
                        {
                            if (item.UserType.PirExtras != null)
                            {
                                userEntity.UserType.PirExtras.CanSendToStaff = userEntity.UserType.PirExtras.CanSendToStaff || item.UserType.PirExtras.CanSendToStaff;
                                userEntity.UserType.PirExtras.CanAnalyzeStaff = userEntity.UserType.PirExtras.CanAnalyzeStaff || item.UserType.PirExtras.CanAnalyzeStaff;
                                userEntity.UserType.PirExtras.CanUpdateTally = userEntity.UserType.PirExtras.CanUpdateTally || item.UserType.PirExtras.CanUpdateTally;
                                userEntity.UserType.PirExtras.CanAnalyzeSupplier = userEntity.UserType.PirExtras.CanAnalyzeSupplier || item.UserType.PirExtras.CanAnalyzeSupplier;
                                userEntity.UserType.PirExtras.CanUploadPartDocumentation = userEntity.UserType.PirExtras.CanUploadPartDocumentation || item.UserType.PirExtras.CanUploadPartDocumentation;
                                userEntity.UserType.PirExtras.CanMarkAsSendParts = userEntity.UserType.PirExtras.CanMarkAsSendParts || item.UserType.PirExtras.CanMarkAsSendParts;
                                userEntity.UserType.PirExtras.CanMarkAsPirComplete = userEntity.UserType.PirExtras.CanMarkAsPirComplete || item.UserType.PirExtras.CanMarkAsPirComplete;
                                userEntity.UserType.PirExtras.CanMarkAsEscalation = userEntity.UserType.PirExtras.CanMarkAsEscalation || item.UserType.PirExtras.CanMarkAsEscalation;
                                userEntity.UserType.PirExtras.CanAnalyze8DFiles = userEntity.UserType.PirExtras.CanAnalyze8DFiles || item.UserType.PirExtras.CanAnalyze8DFiles;
                                userEntity.UserType.PirExtras.CanReviewDocumentation = userEntity.UserType.PirExtras.CanReviewDocumentation || item.UserType.PirExtras.CanReviewDocumentation;
                                userEntity.UserType.PirExtras.CanChangeStaff = userEntity.UserType.PirExtras.CanChangeStaff || item.UserType.PirExtras.CanChangeStaff;
                                userEntity.UserType.PirExtras.CanReviewStaffRejection = userEntity.UserType.PirExtras.CanReviewStaffRejection || item.UserType.PirExtras.CanReviewStaffRejection;
                                userEntity.UserType.PirExtras.CanMarkAsScrapProcessCompleted = userEntity.UserType.PirExtras.CanMarkAsScrapProcessCompleted || item.UserType.PirExtras.CanMarkAsScrapProcessCompleted;
                                userEntity.UserType.PirExtras.CanDownloadPir = userEntity.UserType.PirExtras.CanDownloadPir || item.UserType.PirExtras.CanDownloadPir;
                            }
                        }
                        else
                        {
                            userEntity.UserType.PirExtras = new PirExtraPermits();
                            if (item.UserType.PirExtras != null)
                            {
                                userEntity.UserType.PirExtras.CanSendToStaff = item.UserType.PirExtras.CanSendToStaff;
                                userEntity.UserType.PirExtras.CanAnalyzeStaff = item.UserType.PirExtras.CanAnalyzeStaff;
                                userEntity.UserType.PirExtras.CanUpdateTally = item.UserType.PirExtras.CanUpdateTally;
                                userEntity.UserType.PirExtras.CanAnalyzeSupplier = item.UserType.PirExtras.CanAnalyzeSupplier;
                                userEntity.UserType.PirExtras.CanUploadPartDocumentation = item.UserType.PirExtras.CanUploadPartDocumentation;
                                userEntity.UserType.PirExtras.CanMarkAsSendParts = item.UserType.PirExtras.CanMarkAsSendParts;
                                userEntity.UserType.PirExtras.CanMarkAsPirComplete = item.UserType.PirExtras.CanMarkAsPirComplete;
                                userEntity.UserType.PirExtras.CanMarkAsEscalation = item.UserType.PirExtras.CanMarkAsEscalation;
                                userEntity.UserType.PirExtras.CanAnalyze8DFiles = item.UserType.PirExtras.CanAnalyze8DFiles;
                                userEntity.UserType.PirExtras.CanReviewDocumentation = item.UserType.PirExtras.CanReviewDocumentation;
                                userEntity.UserType.PirExtras.CanChangeStaff = item.UserType.PirExtras.CanChangeStaff;
                                userEntity.UserType.PirExtras.CanReviewStaffRejection = item.UserType.PirExtras.CanReviewStaffRejection;
                                userEntity.UserType.PirExtras.CanMarkAsScrapProcessCompleted = item.UserType.PirExtras.CanMarkAsScrapProcessCompleted;
                                userEntity.UserType.PirExtras.CanDownloadPir = item.UserType.PirExtras.CanDownloadPir;
                            }
                        }

                        //ngTicketsExtras
                        if (userEntity.UserType.NgTicketsExtras != null)
                        {
                            if (item.UserType.NgTicketsExtras != null)
                            {
                                userEntity.UserType.NgTicketsExtras.CanAnalyzeNgTickets = userEntity.UserType.NgTicketsExtras.CanAnalyzeNgTickets || item.UserType.NgTicketsExtras.CanAnalyzeNgTickets;
                                userEntity.UserType.NgTicketsExtras.CanMarkAsPartsMovedToWarehouse = userEntity.UserType.NgTicketsExtras.CanMarkAsPartsMovedToWarehouse || item.UserType.NgTicketsExtras.CanMarkAsPartsMovedToWarehouse;

                            }
                        }
                        else
                        {
                            userEntity.UserType.NgTicketsExtras = new NgTicketsExtraPermits();
                            if (item.UserType.NgTicketsExtras != null)
                            {
                                userEntity.UserType.NgTicketsExtras.CanAnalyzeNgTickets = item.UserType.NgTicketsExtras.CanAnalyzeNgTickets;
                                userEntity.UserType.NgTicketsExtras.CanMarkAsPartsMovedToWarehouse = item.UserType.NgTicketsExtras.CanMarkAsPartsMovedToWarehouse;

                            }
                        }

                        //partStatusExtras
                        if (userEntity.UserType.PartStatusExtras != null)
                        {
                            if (item.UserType.PartStatusExtras != null)
                            {
                                userEntity.UserType.PartStatusExtras.CanMarkAsPartsMovedToReciving = userEntity.UserType.PartStatusExtras.CanMarkAsPartsMovedToReciving || item.UserType.PartStatusExtras.CanMarkAsPartsMovedToReciving;
                                userEntity.UserType.PartStatusExtras.CanMarkAsPartsPacked = userEntity.UserType.PartStatusExtras.CanMarkAsPartsPacked || item.UserType.PartStatusExtras.CanMarkAsPartsPacked;
                                userEntity.UserType.PartStatusExtras.CanUploadFiles = userEntity.UserType.PartStatusExtras.CanUploadFiles || item.UserType.PartStatusExtras.CanUploadFiles;
                                userEntity.UserType.PartStatusExtras.CanFillLocation = userEntity.UserType.PartStatusExtras.CanFillLocation || item.UserType.PartStatusExtras.CanFillLocation;


                            }
                        }
                        else
                        {
                            userEntity.UserType.PartStatusExtras = new PartStatusExtraPermits();
                            if (item.UserType.PartStatusExtras != null)
                            {
                                userEntity.UserType.PartStatusExtras.CanMarkAsPartsMovedToReciving = item.UserType.PartStatusExtras.CanMarkAsPartsMovedToReciving;
                                userEntity.UserType.PartStatusExtras.CanMarkAsPartsPacked = item.UserType.PartStatusExtras.CanMarkAsPartsPacked;
                                userEntity.UserType.PartStatusExtras.CanUploadFiles = item.UserType.PartStatusExtras.CanUploadFiles;
                                userEntity.UserType.PartStatusExtras.CanFillLocation = item.UserType.PartStatusExtras.CanFillLocation;
                            }
                        }

                        //8DPermits
                        if (userEntity.UserType._8DPermits != null)
                        {
                            if (item.UserType._8DPermits != null)
                            {
                                userEntity.UserType._8DPermits.View = userEntity.UserType._8DPermits.View || item.UserType._8DPermits.View;
                                userEntity.UserType._8DPermits.Create = userEntity.UserType._8DPermits.Create || item.UserType._8DPermits.Create;
                                userEntity.UserType._8DPermits.Update = userEntity.UserType._8DPermits.Update || item.UserType._8DPermits.Update;
                                userEntity.UserType._8DPermits.Deactivate = userEntity.UserType._8DPermits.Deactivate || item.UserType._8DPermits.Deactivate;
                                userEntity.UserType._8DPermits.Delete = userEntity.UserType._8DPermits.Delete || item.UserType._8DPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType._8DPermits = new Permits();
                            if (item.UserType._8DPermits != null)
                            {
                                userEntity.UserType._8DPermits.PermitID = item.UserType._8DPermits.PermitID;
                                userEntity.UserType._8DPermits.View = item.UserType._8DPermits.View;
                                userEntity.UserType._8DPermits.Create = item.UserType._8DPermits.Create;
                                userEntity.UserType._8DPermits.Update = item.UserType._8DPermits.Update;
                                userEntity.UserType._8DPermits.Deactivate = item.UserType._8DPermits.Deactivate;
                                userEntity.UserType._8DPermits.Delete = item.UserType._8DPermits.Delete;
                            }
                        }

                        //groupPermits
                        if (userEntity.UserType.GroupPermits != null)
                        {
                            if (item.UserType.GroupPermits != null)
                            {
                                userEntity.UserType.GroupPermits.View = userEntity.UserType.GroupPermits.View || item.UserType.GroupPermits.View;
                                userEntity.UserType.GroupPermits.Create = userEntity.UserType.GroupPermits.Create || item.UserType.GroupPermits.Create;
                                userEntity.UserType.GroupPermits.Update = userEntity.UserType.GroupPermits.Update || item.UserType.GroupPermits.Update;
                                userEntity.UserType.GroupPermits.Deactivate = userEntity.UserType.GroupPermits.Deactivate || item.UserType.GroupPermits.Deactivate;
                                userEntity.UserType.GroupPermits.Delete = userEntity.UserType.GroupPermits.Delete || item.UserType.GroupPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.GroupPermits = new Permits();
                            if (item.UserType.GroupPermits != null)
                            {
                                userEntity.UserType.GroupPermits.PermitID = item.UserType.GroupPermits.PermitID;
                                userEntity.UserType.GroupPermits.View = item.UserType.GroupPermits.View;
                                userEntity.UserType.GroupPermits.Create = item.UserType.GroupPermits.Create;
                                userEntity.UserType.GroupPermits.Update = item.UserType.GroupPermits.Update;
                                userEntity.UserType.GroupPermits.Deactivate = item.UserType.GroupPermits.Deactivate;
                                userEntity.UserType.GroupPermits.Delete = item.UserType.GroupPermits.Delete;
                            }
                        }

                        //reportPermits
                        if (userEntity.UserType.ReportPermits != null)
                        {
                            if (item.UserType.ReportPermits != null)
                            {
                                userEntity.UserType.ReportPermits.View = userEntity.UserType.ReportPermits.View || item.UserType.ReportPermits.View;
                                userEntity.UserType.ReportPermits.Create = userEntity.UserType.ReportPermits.Create || item.UserType.ReportPermits.Create;
                                userEntity.UserType.ReportPermits.Update = userEntity.UserType.ReportPermits.Update || item.UserType.ReportPermits.Update;
                                userEntity.UserType.ReportPermits.Deactivate = userEntity.UserType.ReportPermits.Deactivate || item.UserType.ReportPermits.Deactivate;
                                userEntity.UserType.ReportPermits.Delete = userEntity.UserType.ReportPermits.Delete || item.UserType.ReportPermits.Delete;
                            }
                        }
                        else
                        {
                            userEntity.UserType.ReportPermits = new Permits();
                            if (item.UserType.ReportPermits != null)
                            {
                                userEntity.UserType.ReportPermits.PermitID = item.UserType.ReportPermits.PermitID;
                                userEntity.UserType.ReportPermits.View = item.UserType.ReportPermits.View;
                                userEntity.UserType.ReportPermits.Create = item.UserType.ReportPermits.Create;
                                userEntity.UserType.ReportPermits.Update = item.UserType.ReportPermits.Update;
                                userEntity.UserType.ReportPermits.Deactivate = item.UserType.ReportPermits.Deactivate;
                                userEntity.UserType.ReportPermits.Delete = item.UserType.ReportPermits.Delete;
                            }
                        }
                    }
                }
                if (userEntity != null && userEntity.UserType != null)
                {
                    response.Data = userEntity;
                    response.Success = true;
                    response.Message = "User permits retrieved successfully.";
                }
                else
                {
                    response.Success = false;
                    response.Message = "User or UserType not found.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error retrieving user permits: " + ex.Message;
                return response;
            }

            return response;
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
