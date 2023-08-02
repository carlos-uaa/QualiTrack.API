using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Cors;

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
            return await context.Suppliers.Include(e=>e.Contacts).ThenInclude(l=>l.Contacts).Where(p=>p.IsActive == true).ToListAsync();
        }

        [HttpGet("{id}", Name = "GetSupplier")]
        public async Task<ActionResult<Supplier>> Get(int id)
        {
            return await context.Suppliers.Include(e => e.Contacts).ThenInclude(l => l.Contacts).FirstOrDefaultAsync(x => x.SupplierID == id);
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
                    Description = supplier.Contacts.Description??string.Empty,
                    Contacts = new List<Users>()
                },
                IsActive = true
            };

            if (supplier.Contacts.Contacts != null)
            {
                for (int i = 0; i < supplier.Contacts.Contacts.Count; i++)
                {
                    _supplier.Contacts.Contacts.Add(
                        await context.Users.FirstOrDefaultAsync(e => e.UserID == supplier.Contacts.Contacts.ToList()[i]));
                }
            }

            _supplier.IsActive = true;

            context.Add(_supplier);
            await context.SaveChangesAsync();
            return (Supplier)new CreatedAtRouteResult("GetSupplier", new { id = _supplier.SupplierID }, _supplier).Value;
        }

        [HttpPut]
        public async Task<Supplier?> Put(SupplierDto supplier)
        {

            var _supplier = await context.Suppliers.Include(x=>x.Contacts).Include(x=>x.Contacts.Contacts).FirstOrDefaultAsync(e=>e.SupplierID == supplier.SupplierID);

            _supplier.SupplierName = supplier.SupplierName;
            _supplier.SupplierNumber = supplier.SupplierNumber;
            _supplier.CountryCode = supplier.CountryCode;
            if (_supplier.Contacts == null)
                _supplier.Contacts = new ContactGroup();
            _supplier.Contacts.Description = supplier.Contacts.Description ?? string.Empty;

            var someList = new List<Users>();

            if (supplier.Contacts.Contacts != null)
            {
                foreach (var ids in supplier.Contacts.Contacts)
                {
                    someList.Add(context.Users.Find(ids));
                }
                _supplier.Contacts.Contacts = someList;
            }

            


            await context.SaveChangesAsync();
            return (Supplier)new CreatedAtRouteResult("GetSupplier", new { id = _supplier.SupplierID }, _supplier).Value;
        }

        [HttpDelete("Remove/{id}")]
        [EnableCors]
        public async Task<ActionResult> Delete(int id)
        {
            var supplier = new Supplier { SupplierID = id };
            context.Remove(supplier);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> LogicDelete(int id)
        {
            var item = await context.Suppliers.FirstOrDefaultAsync(p => p.SupplierID == id);

            item.IsActive = false;
            await context.SaveChangesAsync();
            return Ok();
        }
    }
}
