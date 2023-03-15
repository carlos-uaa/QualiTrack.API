using Microsoft.AspNetCore.Mvc;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HelloWorld
    {
        [HttpGet]
        public string Get()
        {
            return "hello world";
        }
    }
}
