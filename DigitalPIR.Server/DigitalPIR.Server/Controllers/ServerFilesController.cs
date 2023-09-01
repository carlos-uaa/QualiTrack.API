using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServerFilesController : ControllerBase
    {
        private readonly IWebHostEnvironment env;

        public ServerFilesController(IWebHostEnvironment env)
        {
            this.env = env;
        }

        [HttpPost("Save")]
        public async Task<ActionResult> SaveFile(string dir, IFormFile file)
        {
            var fullPath = Path.Combine(env.ContentRootPath, dir);
            await using FileStream fs = new(fullPath, FileMode.Create);
            await file.CopyToAsync(fs);
            return Ok();
        }

        [EnableCors]
        [HttpGet("Download")]
        public async Task<ActionResult> DownloadFile(string dir, string type)
        {
            var path = Path.Combine(env.ContentRootPath, dir);

            var memory = new MemoryStream();
            using (var stream = new FileStream(path, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            return File(memory, type, Path.GetFileName(path));
        }
    }
}
