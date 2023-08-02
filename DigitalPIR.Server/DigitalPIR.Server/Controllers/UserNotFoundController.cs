using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.DTOs.UserNotFound;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.Services.EmailService;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [Route("api/UserNotFound")]
    [ApiController]
    public class UserNotFoundController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IMapper _mapper;
        private readonly IEmailService _email;

        public UserNotFoundController(IWebHostEnvironment env, 
            IMapper mapper, IEmailService emailService, DatabaseContext context)
        {
            _email = emailService;
            _env = env;
            _mapper = mapper ??
                throw new ArgumentNullException(nameof(mapper));
            this._context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserNotFoundWithNavigationDetails>>> GetUsersNotFound()
        {
            var userNotFoundEntity =  await _context.UsersNotFound.Where(u => u.IsActive == true).ToListAsync();

            return Ok(_mapper.Map<IEnumerable<UserNotFoundWithNavigationDetails>>(userNotFoundEntity));
        }


        [HttpPost]
        public async Task<ActionResult<UserNotFoundWithNavigationDetails>> CreateUserNotFound(UserNotFoundForCreation newUserNotFound)
        {
            var finaluser = _mapper.Map<UsersNotFound>(newUserNotFound);
            _context.UsersNotFound.Add(finaluser);
            await _context.SaveChangesAsync();

            var UserToReturn = _mapper.Map<UsersNotFound>(finaluser);
            await _context.SaveChangesAsync();

            var emailMessage = _email.CreateEmailMessage("Compas.Cdms@compas-mx.com", $"This user tried to login in Digital PIR: {finaluser.ObjectId} with this Name: {finaluser.Name}");
            _email.Send(emailMessage);

            return Ok(UserToReturn);
        }

        [HttpPut("{userNotFoundId}")]
        public async Task<ActionResult> UpdateUserNotFound(int userNotFoundId, UserNotFoundForUpdateDto userNotFound)
        {

            var userNotFoundEntity = await _context.UsersNotFound.Where(u => u.UserNotFoundId == userNotFoundId).FirstOrDefaultAsync();
            if (userNotFoundEntity == null)
            {
                return NotFound();
            }

            var entityUserNotFound = await _context.UsersNotFound.FirstOrDefaultAsync(u => u.UserNotFoundId == userNotFoundId);

            _mapper.Map(userNotFound, entityUserNotFound);

            _context.SaveChanges();

            return Ok();
        }
    }
}
