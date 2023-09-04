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
        public async Task<ActionResult> SaveFile([FromForm] string dir, IFormFile file)
        {
            dir = Path.Combine(env.ContentRootPath, dir);
            try
            {
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
                // handle them here
            }

            var fullPath = Path.Combine(dir, file.FileName);
            await using FileStream fs = new(fullPath, FileMode.Create);
            await file.CopyToAsync(fs);
            return Ok();
        }

        [HttpPost("Move")]
        public async Task<ActionResult> MoveFiles([FromForm] string old, [FromForm] string nw, [FromForm] string[] names)
        {
            old = Path.Combine(env.ContentRootPath, old);
            nw = Path.Combine(env.ContentRootPath, nw);

            try
            {
                if (!Directory.Exists(nw))
                    Directory.CreateDirectory(nw);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex);
                // handle them here
            }

            foreach (var name in names)
            {
                var fold = Path.Combine(old, name);
                var fnew = Path.Combine(nw, name);

                try
                {
                    System.IO.File.Move(fold, fnew);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }

            }

            return Ok();
        }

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
