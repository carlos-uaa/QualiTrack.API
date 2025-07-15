using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Models.PIR_Models;
using DigitalPIR.Server.Services.Extensions;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PartMasterController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        public PartMasterController(DatabaseContext context, IMapper mapper)
        {
            this.context = context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<PartsResponseDto>>> Get(int page, double entries, int? sortO, string? sortL, string? filter, int? splrID, int? cmpId)
        {
            //entries ??= 10f;
            //page ??= 1;

            //var pageCount = Math.Ceiling( context.PartsMaster.Count(p=>p.IsActive == true) / entries);
            Expression<Func<PartMaster, object>>? keySelectorExp = BuildKeySelector<PartMaster>(sortL);
            int Total;

            List<PartMaster> parts;

            if (filter != null)
            {
                Total = context.PartsMaster.Include(c => c.Company).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                    .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Plant)
                    .Where(p => p.IsActive == true)
                    .Where(p => splrID == null || p.SupplierInfo.SupplierID == splrID)
                    .Where(p => cmpId == null || p.Company.CompanyID == cmpId)
                    .Where(p => p.PartNumber.IndexOf(filter) > -1
                    || (p.AditionalPartNumber != null && EF.Functions.Like(p.AditionalPartNumber.Replace(" ", ""), "%" + filter.Replace(" ", "") + "%"))
                    || p.PartDescription.IndexOf(filter) > -1
                    || p.Plant.Code.IndexOf(filter) > -1
                    || p.SupplierInfo.SupplierName.IndexOf(filter) > -1
                    || p.Model.Description.IndexOf(filter) > -1
                    || p.Company.CompanyName.IndexOf(filter) > -1
                    || p.CompasStaff.DisplayName.IndexOf(filter) > -1
                    || p.MotherCompanyStaff.DisplayName.IndexOf(filter) > -1
                    || p.SupplierInfo.CountryCode.IndexOf(filter) > -1
                    || p.SupplierInfo.SupplierNumber.IndexOf(filter) > -1).Select(p=>p.PartNumber).Count();

                parts = await context.PartsMaster.Include(c => c.Company).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                    .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Plant).Include(c => c.SupplierStaff)
                    .Where(p => p.IsActive == true)
                    .Where(p=> splrID == null || p.SupplierInfo.SupplierID == splrID)
                    .Where(p => cmpId == null || p.Company.CompanyID == cmpId)
                    .Where(p => p.PartNumber.IndexOf(filter) > -1
                    || (p.AditionalPartNumber != null && EF.Functions.Like(p.AditionalPartNumber.Replace(" ", ""), "%" + filter.Replace(" ", "") + "%"))
                    || p.PartDescription.IndexOf(filter) > -1
                    || p.Plant.Code.IndexOf(filter) > -1
                    || p.SupplierInfo.SupplierName.IndexOf(filter) > -1 
                    || p.Model.Description.IndexOf(filter) > -1
                    || p.Company.CompanyName.IndexOf(filter) > -1 
                    || p.CompasStaff.DisplayName.IndexOf(filter) > -1 
                    || p.MotherCompanyStaff.DisplayName.IndexOf(filter) > -1 
                    || p.SupplierInfo.CountryCode.IndexOf(filter) > -1 
                    || p.SupplierInfo.SupplierNumber.IndexOf(filter) > -1)
                    .OrderByDynamic(keySelectorExp, sortO)
                    .Skip((page - 1) * (int)entries)
                    .Take((int)entries)
                    .AsNoTracking()
                    .ToListAsync();
            }
            else
            {
                Total = context.PartsMaster.Include(c => c.Company).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                    .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Plant)
                    .Where(p => p.IsActive == true)
                    .Where(p => splrID == null || p.SupplierInfo.SupplierID == splrID)
                    .Where(p => cmpId == null || p.Company.CompanyID == cmpId).Count();

                parts = await context.PartsMaster.Include(c => c.Company).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                    .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Plant).Include(c => c.SupplierStaff)
                    .Where(p => p.IsActive == true)
                    .Where(p => splrID == null || p.SupplierInfo.SupplierID == splrID)
                    .Where(p => cmpId == null || p.Company.CompanyID == cmpId)
                    .OrderByDynamic(keySelectorExp, sortO)
                    .Skip((page - 1) * (int)entries)
                    .Take((int)entries)
                    .AsNoTracking()
                    .ToListAsync();
            }

            List<ShortPartDto> plist = new List<ShortPartDto>();

            foreach(var part in parts)
            {
                ShortPartDto spd = new ShortPartDto 
                {
                    PartID = part.PartID,
                    Company = new CompanyPartDto { CompanyID = part.Company.CompanyID, CompanyName = part.Company.CompanyName },
                    PartNumber = part.PartNumber,
                    PartDescription = part.PartDescription,
                    AditionalPartNumber = part.AditionalPartNumber,
                };

                if (part.Model != null)
                    spd.Model = new ModelPartDto { Code = part.Model.Code };

                if (part.CompasStaff != null)
                {
                    spd.CompasStaff = new UserPartDto { UserID = part.CompasStaff.UserID, DisplayName = part.CompasStaff.DisplayName ,Email = part.CompasStaff.Email, PhoneNumber = part.CompasStaff.PhoneNumber };

                    if (part.CompasStaff.UserType != null)
                        spd.CompasStaff.UserType = new UtypePartDto { Description = part.CompasStaff.UserType.Description };
                }
                //agregamos al Supplier Staff si es que tiene
                if (part.SupplierStaff != null)
                {
                    spd.SupplierStaff = new UserPartDto { UserID = part.SupplierStaff.UserID, DisplayName = part.SupplierStaff.DisplayName, Email = part.SupplierStaff.Email, PhoneNumber = part.SupplierStaff.PhoneNumber };
                    if (part.SupplierStaff.UserType != null)
                        spd.SupplierStaff.UserType = new UtypePartDto { Description = part.SupplierStaff.UserType.Description };
                }

                if (part.MotherCompanyStaff != null)
                {
                    spd.MotherCompanyStaff = new UserPartDto { UserID = part.MotherCompanyStaff.UserID, DisplayName = part.MotherCompanyStaff.DisplayName ,Email = part.MotherCompanyStaff.Email, PhoneNumber = part.MotherCompanyStaff.PhoneNumber };

                    if (part.MotherCompanyStaff.UserType != null)
                        spd.MotherCompanyStaff.UserType = new UtypePartDto { Description = part.MotherCompanyStaff.UserType.Description };
                }

                if (part.SupplierInfo != null)
                    spd.SupplierInfo = new SupplierPartDto { SupplierID = part.SupplierInfo.SupplierID, SupplierNumber = part.SupplierInfo.SupplierNumber, CountryCode = part.SupplierInfo.CountryCode, SupplierName = part.SupplierInfo.SupplierName };

                if (part.Plant != null)
                    spd.Plant = new PlantPartDto { Code = part.Plant.Code };

                plist.Add(spd);
            }

            return Ok(new PartsResponseDto
            {
                Parts = plist,
                TotalCount = Total
            });

        }

        [HttpGet("{partID}", Name = "getPart")]
        public async Task<ActionResult<PartMaster>> Get(int partID)
        {
            return await context.PartsMaster.Include(c => c.Company).ThenInclude(c=>c.Flags).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                    .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Plant).Include(c => c.SupplierStaff)
                .FirstOrDefaultAsync(x => x.PartID == partID);
        }

        [HttpGet("byPartNumber/{partNumber}")]
        public async Task<ActionResult<PartMaster>> GetByPartNumber(string partNumber)
        {
            PartMaster part = await context.PartsMaster.Include(c => c.Company).ThenInclude(c => c.Flags).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                    .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Plant).Include(c => c.SupplierStaff)
                .FirstOrDefaultAsync(x => x.PartNumber == partNumber);

            if(part == null)
            {
                return new NotFoundResult();
            }
            else { return part; }
        }

        [HttpPatch("editStaff")]
        public async Task<ActionResult> UpdateEngineer([FromForm]int partID, [FromForm] int userID, [FromForm] bool type)
        {
            var part = await context.PartsMaster.FirstOrDefaultAsync(p =>p.PartID == partID);
            var staff = await context.Users.FirstOrDefaultAsync(u => u.UserID == userID);
            try
            {
                if (type)
                {
                    part.CompasStaff = staff;
                    part.CompasStaffUserID = userID;
                }
                else
                {
                    part.MotherCompanyStaff = staff;
                    part.MotherCompanyStaffUserID = userID;
                }

                context.Entry(part).State = EntityState.Modified;

                await context.SaveChangesAsync();
                return new CreatedAtRouteResult("getPart", new { partID = part.PartID }, part);
            }
            catch (Exception ex) 
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> Post(PartsDto part)
        {
            PartMaster _part = new PartMaster();
            _part = mapper.Map<PartMaster>(part);

            _part.Company = context.Companies.FirstOrDefault(c => c.CompanyID == part.CompanyID);
            _part.CompasStaff = context.Users.FirstOrDefault(u => u.UserID == part.StaffUserID);
            //agregamos el supplier staff si es que viene
            if (part.SupplierStaffId != null)
            {
                _part.SupplierStaff = context.Users.FirstOrDefault(u => u.UserID == part.SupplierStaffId);
            }
            if (part.MotherCompanyStaffUserID != null)
            {
                _part.MotherCompanyStaff = context.Users.FirstOrDefault(u => u.UserID == part.MotherCompanyStaffUserID);
            }
            _part.Model = context.VehicleModels.FirstOrDefault(m => m.ModelID == part.ModelID);
            if (part.PlantID != null)
            {
                _part.Plant = context.Plants.FirstOrDefault(p => p.PlantID == part.PlantID);
            }
            _part.SupplierInfo = context.Suppliers.FirstOrDefault(s => s.SupplierID == part.SupplierInfoID);

            _part.IsActive = true;

            context.Add(_part);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partID = _part.PartID }, _part);
        }

        [HttpPut]
        public async Task<ActionResult> Put(PartsDto part)
        {
            //context.Entry(part).State = EntityState.Modified;
            PartMaster _part = new PartMaster();
            //var _part = await context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == part.PartID);

            _part = mapper.Map<PartMaster>(part);

            _part.Company = context.Companies.FirstOrDefault(c => c.CompanyID == part.CompanyID);
            _part.CompasStaff = context.Users.FirstOrDefault(u => u.UserID == part.StaffUserID);

            //actualizamos el supplier staff si es que viene
            if (part.SupplierStaffId != null)
            {
                _part.SupplierStaff = context.Users.FirstOrDefault(u => u.UserID == part.SupplierStaffId);
            }
            if (part.MotherCompanyStaffUserID != null)
            {
                _part.MotherCompanyStaff = context.Users.FirstOrDefault(u => u.UserID == part.MotherCompanyStaffUserID);
            }
            _part.Model = context.VehicleModels.FirstOrDefault(m => m.ModelID == part.ModelID);
            if (part.PlantID != null)
            {
                _part.Plant = context.Plants.FirstOrDefault(p => p.PlantID == part.PlantID);
            }
            _part.SupplierInfo = context.Suppliers.FirstOrDefault(s => s.SupplierID == part.SupplierInfoID);

            context.Entry(_part).State = EntityState.Modified;

            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partID = _part.PartID }, _part);
        }

        [HttpDelete("Remove/{partid}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int partid)
        {
            var part = new PartMaster { PartID = partid };
            context.Remove(part);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }

        protected static Expression<Func<T, object>>? BuildKeySelector<T>(string label)
        {
            var paramExp = Expression.Parameter(typeof(T));

            MemberExpression? propExp;
            MemberExpression? innerPropExp;
            UnaryExpression? convertedExp;
            Expression<Func<T, object>>? keySelectorExp = null;

            switch (label)
            {
                case "pn_field":
                    propExp = Expression.PropertyOrField(paramExp, "PartNumber");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "cp_field":
                    propExp = Expression.PropertyOrField(paramExp, "Company");
                    innerPropExp = Expression.PropertyOrField(propExp, "CompanyName");
                    convertedExp = Expression.Convert(innerPropExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "md_field":
                    propExp = Expression.PropertyOrField(paramExp, "Model");
                    innerPropExp = Expression.PropertyOrField(propExp, "Code");
                    convertedExp = Expression.Convert(innerPropExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "na_field":
                    propExp = Expression.PropertyOrField(paramExp, "PartDescription");
                    convertedExp = Expression.Convert(propExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
                case "sp_field":
                    propExp = Expression.PropertyOrField(paramExp, "SupplierInfo");
                    innerPropExp = Expression.PropertyOrField(propExp, "SupplierName");
                    convertedExp = Expression.Convert(innerPropExp, typeof(object));
                    keySelectorExp = Expression.Lambda<Func<T, object>>(convertedExp, paramExp);
                    break;
            }
            return keySelectorExp;
        }
    }

    public class PartsResponseDto
    {
        public List<ShortPartDto> Parts { get; set; }
        public int TotalCount { get; set; }
    }
}
