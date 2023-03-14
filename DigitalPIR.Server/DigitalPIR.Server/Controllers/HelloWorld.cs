using Microsoft.AspNetCore.Mvc;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloWorld
    {
        [HttpGet]
        public async Task<ActionResult<string>> Get()
        {
            return "hello world";
        }
    }
}
