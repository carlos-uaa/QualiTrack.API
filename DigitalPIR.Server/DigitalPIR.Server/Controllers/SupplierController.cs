using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.DTOs;
using AutoMapper;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SupplierController : ControllerBase
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;

        public SupplierController(DatabaseContext _context, IMapper mapper)
        {
            this.context = _context;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<Supplier>>> Get()
        {
            return await context.Suppliers.Include(e=>e.Contacts).Include(e=>e.Contacts.Contacts).ToListAsync();
        }

        [HttpGet("{id}", Name = "GetSupplier")]
        public async Task<ActionResult<Supplier>> Get(int id)
        {
            return await context.Suppliers.FirstOrDefaultAsync(x => x.SupplierID == id);
        }

        [HttpPost]
        public async Task<Supplier?> Post(SupplierDto supplier)
        {
            var _supplier = new Supplier
            {
                SupplierName = supplier.SupplierName,
                CountryCode = supplier.CountryCode,
                SupplierNumber = supplier.SupplierNumber,
                Contacts = new ContactGroup
                {
                    Description = supplier.ContactGroup.Description,
                    Contacts = new List<Users>()
                }
            };


            for(int i=0; i<supplier.ContactGroup.Contacts.Count; i++)
            {
                _supplier.Contacts.Contacts.Add(
                    await context.Users.FirstOrDefaultAsync(e=> e.UserID == supplier.ContactGroup.Contacts.ToList()[i]));
            }

            context.Add(_supplier);
            await context.SaveChangesAsync();
            return (Supplier)new CreatedAtRouteResult("GetSupplier", new { id = _supplier.SupplierID }, _supplier).Value;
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
