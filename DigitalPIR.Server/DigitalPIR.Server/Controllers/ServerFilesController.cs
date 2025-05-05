using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServerFilesController : ControllerBase
    {
        private readonly IWebHostEnvironment env;
        private readonly AppSettings _appSettings;

        public ServerFilesController(IWebHostEnvironment env, AppSettings appSettings)
        {
            this.env = env;
            this._appSettings = appSettings;
        }

        [HttpPost("PirEvidence/{*path}")]
        public async Task<ActionResult> PirEvidence(string path)
        {
            var filePath = Path.Combine($"{_appSettings.FilePath}/Resources", path);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            try
            {
                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                var contentType = "application/octet-stream";
                return File(fileBytes, contentType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error reading file: {ex.Message}");
            }
        }

        [HttpPost("Recover")]
        public async Task<ActionResult> RecoverMedia([FromForm] string dir, [FromForm] string name)
        {
            dir = Path.Combine(env.ContentRootPath, "wwwroot", dir);
            if (Directory.Exists(dir))
            {
                var full = Path.Combine(dir, name);
                var memory = new MemoryStream();
                using (var file = System.IO.File.OpenRead(full))
                {
                    await file.CopyToAsync(memory);
                }
                memory.Position = 0;

                var provider = new FileExtensionContentTypeProvider();

                if (!provider.TryGetContentType(full, out string contentType))
                {
                    contentType = "application/octet-stream";
                }

                return File(memory, contentType, name);
            }
            return StatusCode(StatusCodes.Status404NotFound);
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
            //await using FileStream fs = new(fullPath, FileMode.Create);
            using (FileStream fs = new(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            return Ok();
        }

        [HttpPost("SaveTrusted")]
        public async Task<ActionResult> SaveFileTrusted([FromForm] string dir, [FromForm] string trusted, IFormFile file)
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

            var fullPath = Path.Combine(dir, trusted);
            using (FileStream fs = new(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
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

            Directory.Delete(old);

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

        [HttpGet("DeleteFile")]
        public async Task<ActionResult> DeleteFile(string dir, string name)
        {
            dir = Path.Combine(env.ContentRootPath, dir);
            if (Directory.Exists(dir))
            {
                var file = Path.Combine(dir, name);
                if (System.IO.File.Exists(file))
                {
                    System.IO.File.Delete(file);
                }
                if (Directory.GetFiles(dir).Any())
                { Directory.Delete(dir); }
            }
            return Ok();
        }

        [HttpGet("DirectoryExist")]
        public async Task<ActionResult<bool>> Existance(string dir)
        {
            return Directory.Exists(Path.Combine(env.ContentRootPath, dir));
        }

        [HttpGet("CreateDirectory")]
        public async Task<ActionResult> CreateDirectory(string dir)
        {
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
            return Ok();
        }

        [HttpGet("RenameDirectory")]
        public async Task<ActionResult> RenameDirectory(string dir, string newdir)
        {
            dir = Path.Combine(env.ContentRootPath, dir);
            newdir = Path.Combine(env.ContentRootPath, newdir);
            if (Directory.Exists(dir))
            {
                Directory.Move(dir, newdir);
            }
            return Ok();
        }

        [HttpGet("DeleteDirectory")]
        public async Task<ActionResult> DeleteDirectory(string dir)
        {
            if (Directory.Exists(dir))
            {
                var files = Directory.GetFiles(dir);
                foreach (var file in files)
                {
                    if (System.IO.File.Exists(file))
                    {
                        System.IO.File.Delete(file);
                    }
                }
                Directory.Delete(dir);
            }
            return Ok();
        }
    }
}
