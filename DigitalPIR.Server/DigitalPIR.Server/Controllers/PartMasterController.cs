using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.DTOs;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PartMasterController : ControllerBase
    {
        private readonly DatabaseContext context;

        public PartMasterController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<PartMaster>>> Get()
        {
            return await context.PartsMaster.ToListAsync();
        }

        [HttpGet("{partNumber}", Name = "getPart")]
        public async Task<ActionResult<PartMaster>> Get (string partNumber)
        {
            return await context.PartsMaster.FirstOrDefaultAsync(x => x.PartNumber == partNumber);
        }

        [HttpPost]
        public async Task<ActionResult> Post(PartMasterDto part)
        {
            var supplier = await context.Suppliers.FindAsync(part.SupplierInfo.SupplierID);

            if (supplier == null)
                return NotFound();

            var company = await context.Companies.FindAsync(part.Company.CompanyID);

            if (company == null)
                return NotFound();

            var model = await context.VehicleModels.FindAsync(part.Model.ModelID);

            if (model == null)
                return NotFound();

            var compas = await context.Users.FindAsync(part.CompasStaffUserID);

            if (compas == null)
                return NotFound();

            var mtcompany = await context.Users.FindAsync(part.MotherCompanyStaffUserID);

            if (mtcompany == null)
                return NotFound();

            var plant = await context.Plants.FindAsync(part.Plant.PlantID);

            if (plant == null)
                return NotFound();

            var _part = new PartMaster
            {
                PartID = part.PartID,
                Company = company,
                PartNumber = part.PartNumber,
                AditionalPartNumber = part.AditionalPartNumber,
                Model = model,
                CompasStaff = compas,
                MotherCompanyStaff = mtcompany,
                PartDescription = part.PartDescription,
                SupplierInfo = supplier,
                Plant = plant,
                Shop = part.Shop
            };

            context.Add(_part);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partNumber = part.PartNumber }, part);
        }

        [HttpPut]
        public async Task<ActionResult> Put (PartMaster part)
        {
            context.Entry(part).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getPart", new { partNumber = part.PartNumber }, part);
        }

        [HttpDelete("{partNumber}")]
        public async Task<ActionResult> Delete (string partNumber)
        {
            var part = new PartMaster { PartNumber = partNumber };
            context.Remove(part);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
