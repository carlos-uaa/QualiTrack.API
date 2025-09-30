using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;
using DigitalPIR.Server.DTOs;
using AutoMapper;
using Microsoft.AspNetCore.Cors;
using DigitalPIR.Server.DTOs.Supplier;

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

        // Paginacion de proveedores
        //[HttpGet]
        //public async Task<ActionResult<List<Supplier>>> Get(int page = 1, int pageSize= 30)
        //{
        //    var supQuery =  context.Suppliers.Include(e => e.WindowPerson)
        //        .Include(e => e.CostumeService)
        //        .Include(e => e.Manager)
        //        .Include(e => e.Director)
        //        .Include(e=>e.Contacts)
        //        .ThenInclude(l=>l.Contacts)
        //        .Where(p=>p.IsActive == true);

        //    var pagedResult = await supQuery
        //                       .Skip((page - 1) * pageSize)
        //                       .Take(pageSize)
        //                       .ToListAsync();

        //    return Ok(pagedResult);
        //}
        [HttpGet]
        public async Task<ActionResult<List<Supplier>>> Get()
        {
            return await context.Suppliers.Include(e => e.WindowPerson).Include(e => e.CostumeService).Include(e => e.Manager).Include(e => e.Director).Include(e => e.Contacts).ThenInclude(l => l.Contacts).Where(p => p.IsActive == true).ToListAsync();
        }

        [HttpGet("{id}", Name = "GetSupplier")]
        public async Task<ActionResult<Supplier>> Get(int id)
        {
            return await context.Suppliers.Include(e => e.WindowPerson).Include(e => e.CostumeService).Include(e => e.Manager).Include(e => e.Director).Include(e => e.Contacts).ThenInclude(l => l.Contacts).FirstOrDefaultAsync(x => x.SupplierID == id);
        }

        [HttpPost]
        public async Task<Supplier?> Post(SupplierDto supplier)
        {
            var _supplier = new Supplier
            {
                SupplierName = supplier.SupplierName,
                CountryCode = supplier.CountryCode,
                SupplierNumber = supplier.SupplierNumber,
                WindowPerson = new SupplierUserInfo
                {
                    SupplierUserID = 0,
                    Name = supplier.WindowPerson.Name,
                    Email = supplier.WindowPerson.Email,
                    PhoneNumber = supplier.WindowPerson.PhoneNumber
                },
                CostumeService = new SupplierUserInfo
                {
                    SupplierUserID = 0,
                    Name = supplier.CostumeService.Name,
                    Email = supplier.CostumeService.Email,
                    PhoneNumber = supplier.CostumeService.PhoneNumber
                },
                Manager = new SupplierUserInfo
                {
                    SupplierUserID = 0,
                    Name = supplier.Manager.Name,
                    Email = supplier.Manager.Email,
                    PhoneNumber = supplier.Manager.PhoneNumber
                },
                Director = new SupplierUserInfo
                {
                    SupplierUserID = 0,
                    Name = supplier.Director.Name,
                    Email = supplier.Director.Email,
                    PhoneNumber = supplier.Director.PhoneNumber
                },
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

            var _supplier = await context.Suppliers.Include(e => e.WindowPerson).Include(e => e.CostumeService).Include(e => e.Manager).Include(e => e.Director).Include(x=>x.Contacts).Include(x=>x.Contacts.Contacts).FirstOrDefaultAsync(e=>e.SupplierID == supplier.SupplierID);
            

            //se valida si tanto el windowperson, customeservice, manager y director del supplierDto no vengan vacios y asi crear la instancia en la entidad _supplier y asignarla
            if (_supplier.WindowPerson == null && supplier.WindowPerson.Name!="")
            {
                _supplier.WindowPerson = new SupplierUserInfo();
                _supplier.WindowPerson.Name = supplier.WindowPerson.Name;
                _supplier.WindowPerson.Email = supplier.WindowPerson.Email;
                _supplier.WindowPerson.PhoneNumber = supplier.WindowPerson.PhoneNumber;
            }
                

            if (_supplier.CostumeService == null && supplier.CostumeService.Name!="")
            {
                _supplier.CostumeService = new SupplierUserInfo();
                _supplier.CostumeService.Name = supplier.CostumeService.Name;
                _supplier.CostumeService.Email = supplier.CostumeService.Email;
                _supplier.CostumeService.PhoneNumber = supplier.CostumeService.PhoneNumber;
            }
                

            if (_supplier.Manager == null && supplier.Manager.Name != "")
            {
                _supplier.Manager = new SupplierUserInfo();
                _supplier.Manager.Name = supplier.Manager.Name;
                _supplier.Manager.Email = supplier.Manager.Email;
                _supplier.Manager.PhoneNumber = supplier.Manager.PhoneNumber;
            }
               

            if (_supplier.Director == null && supplier.Director.Name != "")
            {
                _supplier.Director = new SupplierUserInfo();
                _supplier.Director.Name = supplier.Director.Name;
                _supplier.Director.Email = supplier.Director.Email;
                _supplier.Director.PhoneNumber = supplier.Director.PhoneNumber;
            }
               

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

        [HttpPost("AddSupplierUserInfoToSupplier")]
        public async Task<ActionResult<ServiceResponse<bool>>>AddSupplierUserInfoToSupplier(SupplierUserInfoDto supplierUserInfo, int supplierId, string type)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                // Verificar si el Supplier existe
                var supplier = await context.Suppliers.Include(s => s.WindowPerson)
                    .Include(s => s.CostumeService)
                    .Include(s => s.Manager)
                    .Include(s => s.Director)
                    .FirstOrDefaultAsync(s => s.SupplierID == supplierId);
                if (supplier == null)
                {
                    response.Success = false;
                    response.Message = "Supplier not found.";
                    return NotFound(response);
                }
                else
                {
                    // Crear un nuevo SupplierUserInfo y asignarlo al Supplier según el tipo
                    var newSupplierUserInfo = new SupplierUserInfo
                    {
                        Name = supplierUserInfo.Name,
                        Email = supplierUserInfo.Email,
                        PhoneNumber = supplierUserInfo.PhoneNumber
                    };
                    await context.SupplierUserInfo.AddAsync(newSupplierUserInfo);
                    await context.SaveChangesAsync(); 

                    switch (type)
                    {
                        case "WP":
                            supplier.WindowPerson = newSupplierUserInfo;
                            break;
                        case "CS":
                            supplier.CostumeService = newSupplierUserInfo;
                            break;
                        case "MG":
                            supplier.Manager = newSupplierUserInfo;
                            break;
                        case "DT":
                            supplier.Director = newSupplierUserInfo;
                            break;
                        default:
                            response.Success = false;
                            response.Message = "Invalid type specified.";
                            return BadRequest(response);
                    }
                    await context.SaveChangesAsync();
                    response.Data = true;
                    response.Success = true;
                    response.Message = "Supplier user info added successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return BadRequest(response);
            }
            return response;
        }

        [HttpPut("UpdateSupplierInfo")]
        public async Task<ActionResult<ServiceResponse<bool>>> UpdateSupplierUserInfo(SupplierUserInfoDto supplierUserInfo)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                // Verificar si el SupplierUserInfo existe
                var supplierInfoToUpdate = await context.SupplierUserInfo
                    .FirstOrDefaultAsync(s => s.SupplierUserID == supplierUserInfo.SupplierUserID);
                if (supplierInfoToUpdate == null)
                {
                    response.Success = false;
                    response.Message = "Supplier user info not found.";
                    return NotFound(response);
                }
                else
                {
                    // Actualizar los campos del SupplierUserInfo
                    supplierInfoToUpdate.Name = supplierUserInfo.Name;
                    supplierInfoToUpdate.Email = supplierUserInfo.Email;
                    supplierInfoToUpdate.PhoneNumber = supplierUserInfo.PhoneNumber;                   
                    await context.SaveChangesAsync();
                    response.Data = true;
                    response.Success = true;
                    response.Message = "Supplier user info updated successfully.";
                }


            }
            catch(Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return BadRequest(response);
            }

            return response;
        }

        [HttpDelete("DeleteSupplierUserInfo")]
        public async Task<ActionResult<ServiceResponse<bool>>>DeleteSupplierUserInfo(int supplierUserInfoId, int supplierId, string type)
        {
            var response = new ServiceResponse<bool>();
            try
            {
                //quitamos la relacion del supplierUserInfo con el supplier dependiendo de su tipo
                var supplier = await context.Suppliers.Include(s => s.WindowPerson)
                    .Include(s => s.CostumeService)
                    .Include(s => s.Manager)
                    .Include(s => s.Director)
                    .FirstOrDefaultAsync(s => s.SupplierID == supplierId);
                if (supplier == null)
                {
                    response.Success = false;
                    response.Message = "Supplier not found.";
                    return NotFound(response);
                }
                else
                {
                    switch (type)
                    {
                        case "WP":
                            if (supplier.WindowPerson != null )
                            {
                                supplier.WindowPerson = null;
                            }
                            break;
                        case "CS":
                            if (supplier.CostumeService != null)
                            {
                                supplier.CostumeService = null;
                            }
                            break;
                        case "MG":
                            if (supplier.Manager != null)
                            {
                                supplier.Manager = null;
                            }
                            break;
                        case "DT":
                            if (supplier.Director != null)
                            {
                                supplier.Director = null;
                            }
                            break;
                        default:
                            response.Success = false;
                            response.Message = "Invalid type specified.";
                            return BadRequest(response);
                    }
                    await context.SaveChangesAsync();

                    // Eliminar el SupplierUserInfo
                    var supplierUserInfo = await context.SupplierUserInfo.FindAsync(supplierUserInfoId);
                    if (supplierUserInfo == null)
                    {
                        response.Success = false;
                        response.Message = "Supplier user info not found.";
                        return NotFound(response);
                    }
                    context.SupplierUserInfo.Remove(supplierUserInfo);
                    await context.SaveChangesAsync();
                    response.Data = true;
                    response.Success = true;
                    response.Message = "Supplier user info deleted successfully.";
                }


            }
            catch(Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return BadRequest(response);
            }

            return response;
        }


        [HttpPost("AddWPsToBeNotified")]
        public async Task<IActionResult> AddAdditionalSuppliers([FromBody] AdditionalWindowPersonToBeNotified dto)
        {
            var supplier = await context.Suppliers
                .Include(p => p.AdditionalWPsToBeNotified)
                .FirstOrDefaultAsync(p => p.SupplierID == dto.SupplierID);

            if (supplier == null)
                return NotFound($"Supplier with ID {dto.SupplierID} not found");

            var users = await context.Users
                .Where(u => dto.UserIds.Contains(u.UserID))
                .ToListAsync();

            if (users.Count != dto.UserIds.Count)
                return BadRequest("One or more user IDs are invalid.");

            supplier.AdditionalWPsToBeNotified.Clear(); // elimina todas las relaciones actuales
            supplier.AdditionalWPsToBeNotified.AddRange(users); // agrega las nuevas

            await context.SaveChangesAsync();
            Console.WriteLine($"Added {users.Count} users as AdditionalWPs to Supplier {dto.SupplierID}");
            return Ok(true);
        }

        [HttpGet("{id}/AdditionalWPs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<Users>>> GetAdditionalWPsToBeNotified(int id)
        {
            var supplier = await context.Suppliers
                .Include(p => p.AdditionalWPsToBeNotified)
                .FirstOrDefaultAsync(p => p.SupplierID == id);

            if (supplier == null) return NotFound($"PIR with ID {id} not found");

            var result = supplier.AdditionalWPsToBeNotified.ToList();

            return Ok(result);
        }

    }
}
