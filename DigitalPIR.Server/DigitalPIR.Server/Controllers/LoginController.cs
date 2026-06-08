using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Plugins;
using System.Net;
using System.Text;
using System.Text.Json;
using DigitalPIR.Server.DTOs.ADUser;
using DigitalPIR.Server.Configurations;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("login")]
    public class LoginController : ControllerBase
    {
        private readonly DatabaseContext _context;

        public LoginController(DatabaseContext context) { _context = context; }

        [HttpPost]
        public async Task<IActionResult> Login(Credentials user)
        {
            if (user == null || string.IsNullOrWhiteSpace(user.LoginName))
            {
                return BadRequest("El nombre de usuario es requerido.");
            }

            try
            {
                var usuarioDb = await _context.Users
                    .FirstOrDefaultAsync(u => u.UserPrincipalName == user.LoginName);

                if (usuarioDb == null)
                {
                    return Unauthorized("Usuario o contraseña incorrectos.");
                }

                string passwordInput = user.Password ?? string.Empty;
                string passwordDb = usuarioDb.Password ?? string.Empty;

                if (passwordInput != passwordDb)
                {
                    return Unauthorized("Usuario o contraseña incorrectos.");
                }

                var responseUser = new AD_User
                {
                    displayName = usuarioDb.DisplayName,
                    userPrincipalName = usuarioDb.UserPrincipalName,
                    mail = usuarioDb.Email,
                    dn = null,
                    distinguishedName = null,
                    sAMAccountName = usuarioDb.UserPrincipalName,
                    whenCreated = null,
                    pwdLastSet = null,
                    userAccountControl = null,
                    sn = null,
                    givenName = null,
                    cn = null
                };

                // Retornamos el objeto tal como lo esperaba el result.response anterior
                return Ok(responseUser);
            }
            catch (Exception ex)
            {
                // Es buena práctica loggear la excepción 'ex' aquí si tienes un Logger
                return StatusCode(500, "Error interno en el servidor.");
            }
        }
    }

    public class Credentials
    {
        public string LoginName { get; set; }
        public string Password { get; set; }
    }
}
