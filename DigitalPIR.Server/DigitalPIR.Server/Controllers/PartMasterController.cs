using AutoMapper;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        public async Task<ActionResult<List<PartMaster>>> Get()
        {
            return await context.PartsMaster.Include(c => c.Company).Include(c => c.Company.Flags).Include(c => c.CompasStaff).Include(c => c.MotherCompanyStaff)
                .Include(c => c.SupplierInfo).Include(c => c.Model).Include(c => c.Company).Include(c => c.Model.Company).Include(c=> c.Plant).ToListAsync();
        }

        [HttpGet("{partID}", Name = "getPart")]
        public async Task<ActionResult<PartMaster>> Get (int partID)
        {
            return await context.PartsMaster.FirstOrDefaultAsync(x => x.PartID == partID);
        }

        [HttpPost]
        public async Task<ActionResult> Post(PartsDto part)
        {
            PartMaster _part = new PartMaster();
            _part = mapper.Map<PartMaster>(part);

            _part.Company = context.Companies.FirstOrDefault(c => c.CompanyID == part.CompanyID);
            _part.CompasStaff = context.Users.FirstOrDefault(u => u.UserID == part.StaffUserID);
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

            
            context.Add(_part);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partID = _part.PartID }, _part);
        }

        [HttpPut]
        public async Task<ActionResult> Put (PartsDto part)
        {
            //context.Entry(part).State = EntityState.Modified;
            //var _part = await context.PartsMaster.FirstOrDefaultAsync(p => p.PartID == part.PartID);
            PartMaster _part = new PartMaster();

            _part = mapper.Map<PartMaster>(part);

            _part.Company = context.Companies.FirstOrDefault(c => c.CompanyID == part.CompanyID);
            _part.CompasStaff = context.Users.FirstOrDefault(u => u.UserID == part.StaffUserID);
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
            return new CreatedAtRouteResult("getPart", new { partNumber = part.PartNumber }, part);
        }

        [HttpDelete("{partid}")]
        public async Task<ActionResult> Delete (int partid)
        {
            var part = new PartMaster { PartID = partid };
            context.Remove(part);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
