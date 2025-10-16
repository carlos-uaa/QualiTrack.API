using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.Models.PIR_Models;
using FFMpegCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ServerFilesController : ControllerBase
    {
        private readonly IWebHostEnvironment env;
        private readonly AppSettings _appSettings;
        private readonly DatabaseContext _context;

        public ServerFilesController(IWebHostEnvironment env, IOptions<AppSettings> appSettings, DatabaseContext context)
        {
            this.env = env;
            this._appSettings = appSettings.Value;
            _context = context;
        }

        //Added by Carlos
        private string GetMimeType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        //Added by Carlos
        [HttpGet("GetFileById")]
        public async Task<IActionResult> GetFileById([FromQuery] int fileId, int pirId)
        {
            try
            {
                var file = await _context.FileUpload.FirstOrDefaultAsync(f => f.FileUploadId == fileId);

                if (file == null)
                    return NotFound($"Archivo no encontrado. FileID: {fileId}, PirID: {pirId}");

                PIR pir = await _context.PIR
                    .Include(p => p.Q3)
                    .Include(p => p.Attachments)
                    .Include(p => p.RANWarranty)
                    .Include(p => p.RejectDocumentation)
                    .Include(p => p.Documentation)
                    .Include(p => p.Plan)
                        .ThenInclude(plan => plan.InitialFile)
                    .Include(p => p.Plan)
                        .ThenInclude(plan => plan.FinalFile)
                    .Include(p => p.Company)
                        .ThenInclude(p => p.Flags)
                    .FirstOrDefaultAsync(p => p.PIRID == pirId);

                if (pir == null)
                    return NotFound("PIR no encontrado.");

                string objectivePath = string.Empty;

                if (pir.Q3 != null && pir.Q3.Any(f => f.FileUploadId == fileId))
                {
                    objectivePath = Path.Combine(_appSettings.FilePath, "uploads\\supplierdocumentation\\Q3", pir.ControlNumber);
                }
                else if (pir.Attachments != null && pir.Attachments.Any(f => f.FileUploadId == fileId))
                {
                    objectivePath = Path.Combine(_appSettings.FilePath, "uploads\\attachents");
                }
                else if (pir.RANWarranty != null && pir.RANWarranty.Any(f => f.FileUploadId == fileId))
                {
                    objectivePath = Path.Combine(_appSettings.FilePath, "uploads\\supplierdocumentation\\RANWarranty", pir.ControlNumber);
                }
                else if (pir.RejectDocumentation != null && pir.RejectDocumentation.Any(f => f.FileUploadId == fileId))
                {
                    objectivePath = Path.Combine(_appSettings.FilePath, "RejectDocumentation", pir.ControlNumber);
                }
                else if (pir.Plan != null && ((pir.Plan.InitialFile != null && pir.Plan.InitialFile.FileUploadId == fileId) || (pir.Plan.FinalFile != null && pir.Plan.FinalFile.FileUploadId == fileId)))
                {
                    objectivePath = Path.Combine(_appSettings.FilePath, "uploads\\8Dattachments", pir.ControlNumber);
                }
                else if (pir.Documentation != null && pir.Documentation.Any(f => f.FileUploadId == fileId))
                {
                    objectivePath = Path.Combine(_appSettings.FilePath, $"uploads\\documentation\\{pir.Company.Flags.DocumentationName}", pir.ControlNumber);
                }

                string filesPath = Path.Combine(_appSettings.FilePath, "Resources");
                string route = Path.Combine(filesPath, objectivePath);
                string fullPath = Path.Combine(route, file.StorageFileName);

                if (!System.IO.File.Exists(fullPath))
                    return NotFound("Archivo físico no encontrado.");

                var stream = System.IO.File.OpenRead(fullPath);
                string contentType = file.ContentType ?? GetMimeType(file.StorageFileName);

                return File(stream, contentType, file.FileName);
            }
            catch (Exception ex) 
            { 
                return StatusCode(500, $"Error al obtener el archivo: {ex.Message}");
            }
        }

        //Endpoint de prueba de compresion de video
        [HttpPost("CompressVideo")]
        public IActionResult CompressVideo([FromBody] string relativePath)
        {
            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // Construir ruta completa
                string fullPath = Path.Combine(_appSettings.FilePath, "Resources");
                string inputPath = Path.Combine(fullPath, relativePath);

                if (!System.IO.File.Exists(inputPath))
                    return NotFound("El archivo original no existe.");

                // Ruta de salida
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + "_compressed.mp4";
                string outputPath = Path.Combine(_appSettings.FilePath, "Tools\\FFMpeg\\Compressed", outputFileName);

                // Crear carpeta de salida si no existe
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Comprimir usando FFMpegCore
                FFMpegCore.FFMpegArguments
                    .FromFileInput(inputPath)
                    .OutputToFile(outputPath, overwrite: true, options => options
                        .WithVideoCodec(FFMpegCore.Enums.VideoCodec.LibX264)
                        .WithConstantRateFactor(28)
                        .WithAudioCodec(FFMpegCore.Enums.AudioCodec.Aac)
                        .WithFastStart()
                    )
                    .ProcessSynchronously();

                stopwatch.Stop();

                // Obtener tamaños
                long originalSize = new FileInfo(inputPath).Length;
                long compressedSize = new FileInfo(outputPath).Length;

                // Retornar evidencia
                return Ok(new
                {
                    Compressed = true,
                    OriginalFile = inputPath,
                    CompressedFile = outputPath,
                    OriginalSizeMB = Math.Round(originalSize / 1024.0 / 1024.0, 2),
                    CompressedSizeMB = Math.Round(compressedSize / 1024.0 / 1024.0, 2),
                    TimeElapsedSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 2)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Compressed = false,
                    Error = ex.Message
                });
            }
        }

        //Endpoint de prueba de compresion Fuerte de video
        [HttpPost("StrongCompressVideo")]
        public IActionResult StrongCompressVideo([FromBody] string relativePath)
        {
            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // Construir ruta completa
                string fullPath = Path.Combine(_appSettings.FilePath, "Resources");
                string inputPath = Path.Combine(fullPath, relativePath);

                if (!System.IO.File.Exists(inputPath))
                    return NotFound("El archivo original no existe.");

                // Ruta de salida
                string outputFileName = Path.GetFileNameWithoutExtension(inputPath) + "_compressed.mp4";
                string outputPath = Path.Combine(_appSettings.FilePath, "Tools\\FFMpeg\\Compressed", outputFileName);

                // Crear carpeta de salida si no existe
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                var args = $"-i \"{inputPath}\" -c:v libx264 -preset ultrafast -crf 30 -c:a aac -b:a 64k \"{outputPath}\"";

                // Comprimir usando FFMpegCore
                FFMpegCore.FFMpegArguments
                    .FromFileInput(inputPath)
                    .OutputToFile(outputPath, overwrite: true, options => options
                        .WithVideoCodec(FFMpegCore.Enums.VideoCodec.LibX264)
                        .WithCustomArgument("-preset ultrafast")
                        .WithCustomArgument("-crf 32")
                        .WithCustomArgument("-b:a 64k")
                        .WithCustomArgument("-vf scale=640:-2")
                        .WithCustomArgument("-map_metadata -1")
                        .WithCustomArgument("-g 90")
                        .WithAudioCodec(FFMpegCore.Enums.AudioCodec.Aac)
                        .WithFastStart()
                    )
                    .ProcessSynchronously();

                stopwatch.Stop();

                // Obtener tamaños
                long originalSize = new FileInfo(inputPath).Length;
                long compressedSize = new FileInfo(outputPath).Length;

                // Retornar evidencia
                return Ok(new
                {
                    Compressed = true,
                    OriginalFile = inputPath,
                    CompressedFile = outputPath,
                    OriginalSizeMB = Math.Round(originalSize / 1024.0 / 1024.0, 2),
                    CompressedSizeMB = Math.Round(compressedSize / 1024.0 / 1024.0, 2),
                    TimeElapsedSeconds = Math.Round(stopwatch.Elapsed.TotalSeconds, 2)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Compressed = false,
                    Error = ex.Message
                });
            }
        }

        [HttpGet("PirVideo/{*path}")]
        public async Task<IActionResult> GetCompressedVideo(string path)
        {
            try
            {
                // 🔧 Normalizar y validar ruta
                path = Path.GetFullPath(path.Replace('/', '\\'));

                if (!path.StartsWith(_appSettings.FilePath, StringComparison.OrdinalIgnoreCase))
                    return Forbid();

                if (!System.IO.File.Exists(path))
                    return NotFound("Archivo original no encontrado.");

                // 📦 Ruta de salida comprimida
                string outputFileName = Path.GetFileNameWithoutExtension(path) + "_compressed.mp4";
                string outputPath = Path.Combine(_appSettings.FFMpegPath, "Temp", outputFileName);

                // 🧠 Comprimir usando FFmpegCore
                await FFMpegCore.FFMpegArguments
                    .FromFileInput(path)
                    .OutputToFile(outputPath, overwrite: true, options => options
                        .WithVideoCodec(FFMpegCore.Enums.VideoCodec.LibX264)
                        .WithCustomArgument("-preset ultrafast")
                        .WithCustomArgument("-crf 32")
                        .WithCustomArgument("-b:a 64k")
                        .WithCustomArgument("-vf scale=640:-2")
                        .WithCustomArgument("-map_metadata -1")
                        .WithCustomArgument("-g 90")
                        .WithAudioCodec(FFMpegCore.Enums.AudioCodec.Aac)
                        .WithFastStart()
                    )
                    .ProcessAsynchronously();

                // 🎯 Retornar archivo comprimido
                var contentType = "video/mp4";
                var stream = new FileStream(outputPath, FileMode.Open, FileAccess.Read, FileShare.Read);

                // ⚠️ Eliminar el archivo después de servirlo
                //System.IO.File.Delete(outputPath);

                return File(stream, contentType, outputFileName, enableRangeProcessing:true);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error procesando el video: {ex.Message} \n Inner Exception: {ex.InnerException}");
            }
        }

        [HttpGet("PirVideoThumbnail")]
        public async Task<string> GetVideoThumbnail([FromQuery] string path)
        {
            try
            {
                // Ruta real en el servidor externo
                string fullPath = Path.Combine(_appSettings.FilePath, "Resources", path);

                if (!System.IO.File.Exists(fullPath))
                    return null;

                // Generar thumbnail temporal
                string tempFolder = FFMpegCore.GlobalFFOptions.Current.TemporaryFilesFolder;
                string thumbPath = Path.Combine(tempFolder, $"{Guid.NewGuid()}.jpg");

                // 🧠 Generar thumbnail con FFMpegCore
                await FFMpegArguments
                    .FromFileInput(fullPath)
                    .OutputToFile(thumbPath, overwrite: true, options => options
                        .Seek(TimeSpan.FromSeconds(0.1))   // segundo 1
                        .WithFrameOutputCount(1)
                        .WithCustomArgument("-preset ultrafast")
                    )
                    .ProcessAsynchronously();

                var info = new FileInfo(thumbPath);
                Console.WriteLine($"Thumbnail size: {info.Length} bytes");

                // Convertir a base64
                var bytes = await System.IO.File.ReadAllBytesAsync(thumbPath);
                System.IO.File.Delete(thumbPath); // borra el archivo temporal
                return $"data:image/jpeg;base64,{Convert.ToBase64String(bytes)}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generando thumbnail: {ex.Message}");
                return null;
            }
        }

        private string GetVideoType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension switch
            {
                ".mp4" => "video/mp4",
                ".webm" => "video/webm",
                ".ogg" => "video/ogg",
                _ => "application/octet-stream"
            };
        }

        //Added by Carlos
        [HttpPost("PirEvidence/{*path}")]
        public async Task<ActionResult> PirEvidence(string path)
        {
            //var filePath = Path.Combine($"{_appSettings.FilePath}/Resources", path);

            if (!System.IO.File.Exists(path))
                return NotFound();

            try
            {
                var fileBytes = await System.IO.File.ReadAllBytesAsync(path);
                var contentType = "application/octet-stream";
                return File(fileBytes, contentType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error reading file: {ex.Message}");
            }
        }

        [HttpPost("GetImageBase64")]
        public async Task<IActionResult> GetImageBase64([FromForm] string uri)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(uri) || !System.IO.File.Exists(uri))
                    return NotFound("La imagen no fue encontrada en la ruta especificada.");

                var imageBytes = await System.IO.File.ReadAllBytesAsync(uri);
                var base64 = Convert.ToBase64String(imageBytes);
                var contentType = GetContentType(uri);

                var result = new
                {
                    contentType,
                    base64Data = base64
                };

                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al recuperar la imagen.");
            }
        }

        private string GetContentType(string path)
        {
            var extension = Path.GetExtension(path).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };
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
