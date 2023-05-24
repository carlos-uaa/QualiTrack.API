using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Cors;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class ModelsController: ControllerBase
    {
        private readonly DatabaseContext context;
        public ModelsController(DatabaseContext context) 
        {
            this.context = context;
        }
        /*[HttpGet]
        public async Task<ActionResult<List<VehicleModel>>> Get([FromQuery] Paginacion paginacion, [FromQuery] string supplier)
        //public async Task<ActionResult<List<VehicleModel>>> Get([FromQuery] Paginacion paginacion)
        {
            var queryable = context.VehicleModels.AsQueryable();
            if (!string.IsNullOrEmpty(supplier))
            {
                queryable = queryable.Where(x => x.MotherCompany.Contains(supplier));
            }
            await HttpContext.InsertParametersPaginationOnResponse(queryable, paginacion.CantidadaMostrar);
            return await queryable.Paginar(paginacion).ToListAsync();
        }*/
        [HttpGet]
        public async Task<ActionResult<List<VehicleModel>>> Get()
        {

            return await context.VehicleModels.Include(e => e.Company).Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("{modelId}", Name = "getModel")]
        public async Task<ActionResult<VehicleModel>> Get(int modelId)
        {
            return await context.VehicleModels.FirstOrDefaultAsync( x => x.ModelID == modelId);
        }

        [HttpPost]
        public async Task<ActionResult> Post(VehicleModel vehicleModel)
        {
            vehicleModel.Company = await context.Companies.FirstOrDefaultAsync( c => c.CompanyID == vehicleModel.Company.CompanyID);
            context.Add(vehicleModel);
            await context.SaveChangesAsync();
            return new CreatedAtRouteResult("getModel", new { modelId = vehicleModel.ModelID}, vehicleModel);
        }

        [HttpPut]
        public async Task<VehicleModel> Put (VehicleModel vehicleModel)
        {
            vehicleModel.Company = await context.Companies.FirstOrDefaultAsync(c => c.CompanyID == vehicleModel.Company.CompanyID);
            context.Entry(vehicleModel).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return (VehicleModel)new CreatedAtRouteResult("getModel", new { modelId = vehicleModel.ModelID }, vehicleModel).Value;
        }

        [HttpDelete("Remove/{modelId}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int modelId)
        {
            var vehicleModel = new VehicleModel { ModelID = modelId };
            context.Remove(vehicleModel);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.VehicleModels.FirstOrDefaultAsync(p => p.ModelID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
