using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloWorld: ControllerBase
    {
        private readonly IConfiguration _configuration;

        public HelloWorld(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("Bdd")]
        public ActionResult Hello()
        {
            try
            {
                using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    connection.Open();
                    return Ok("Connection to DB successful");
                }
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Connection failed: {ex.Message}");
            }
        }

        [HttpGet("Api")]
        public ActionResult HelloApi()
        {
            return Ok("I work, hello world");
        }
    }
}
