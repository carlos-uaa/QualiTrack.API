using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SupplierController : ControllerBase
    {
        private readonly DatabaseContext context;

        public SupplierController(DatabaseContext _context)
        {
            this.context = _context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Supplier>>> Get()
        {
            return await context.Suppliers.ToListAsync();
        }

        [HttpGet("{id}", Name = "GetSupplier")]
        public async Task<ActionResult<Supplier>> Get(int id)
        {
            return await context.Suppliers.FirstOrDefaultAsync(x => x.SupplierID == id);
        }

        [HttpPost]
        public async Task<Supplier?> Post(Supplier supplier)
        {
            context.Add(supplier);
            await context.SaveChangesAsync();
            return (Supplier)new CreatedAtRouteResult("GetSupplier", new { id = supplier.SupplierID }, supplier).Value;
        }

        [HttpPut]
        public async Task<Supplier?> Put(Supplier supplier)
        {
            context.Entry(supplier).State = EntityState.Modified;
            await context.SaveChangesAsync();
            return (Supplier)new CreatedAtRouteResult("GetSupplier", new { id = supplier.SupplierID }, supplier).Value;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var supplier = new Supplier { SupplierID = id };
            context.Remove(supplier);
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
