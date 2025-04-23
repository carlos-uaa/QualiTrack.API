using DigitalPIR.Server.Configurations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using System.Net.Http;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ExternalCallsController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly AppSettings _appSettings;

        public ExternalCallsController(HttpClient httpClient, IOptions<AppSettings> appSettings)
        {
            this._httpClient = httpClient;
            this._appSettings = appSettings.Value;
        }

        [HttpPost("PirEvidenceExternal")]
        public async Task<IActionResult> PirEvidenceExternal([FromForm] string path)
        {
            string relativePath = Path.GetRelativePath(_appSettings.FilePath, path).Replace('\\', '/');
            var stream = await _httpClient.GetStreamAsync($"ServerFiles/PirEvidence/{relativePath}");

            string contentType = GetMimeType(relativePath);
            return File(stream, contentType);
        }

        [HttpPost("RecoverFromExternal")]
        public async Task<IActionResult> RecoverFromExternal([FromForm] string dir, [FromForm] string name)
        {
            try
            {
                string relativePath = Path.GetRelativePath(_appSettings.FilePath, dir).Replace('\\', '/');
                var path = Path.GetDirectoryName(relativePath);
                var formData = new MultipartFormDataContent
                {
                    { new StringContent(path), "dir" },
                    { new StringContent(name), "name" }
                };

                var response = await _httpClient.PostAsync("Recover", formData);

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "No se pudo obtener el archivo desde la API externa.");

                var content = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";

                return File(content, contentType, name);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al comunicarse con la API externa.");
            }
        }

        private string GetMimeType(string fileName)
        {
            var provider = new FileExtensionContentTypeProvider();
            return provider.TryGetContentType(fileName, out var mime)
                ? mime
                : "application/octet-stream";
        }
    }
}
