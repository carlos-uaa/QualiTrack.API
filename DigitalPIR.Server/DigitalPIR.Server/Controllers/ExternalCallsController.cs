using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Text.Json;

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

        [HttpGet("DownloadFile")]
        public async Task<IActionResult> DownloadFile([FromQuery] int fileId, int pirId)
        {
            string localApiUrl = $"ServerFiles/GetFileById?fileId={fileId}&pirId={pirId}";

            var response = await _httpClient.GetAsync(localApiUrl);
            if (!response.IsSuccessStatusCode)
                return NotFound("No se pudo obtener el archivo desde el servidor local.");

            var stream = await response.Content.ReadAsStreamAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            var contentDisposition = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "archivo";

            return File(stream, contentType, contentDisposition);
        }

        [HttpPost("UploadFromExternal")]
        public async Task<ActionResult<FileUpload>> UploadFromExternal([FromBody] MultipartFormDataContent file, [FromQuery] int pirId, [FromQuery] int type)
        {
            var response = await _httpClient.PostAsync($"Files/UploadSupplierDocumentation?pirId={pirId}&type={type}", file);

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, "Error al subir el archivo al servidor local.");
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            try
            {
                var result = JsonSerializer.Deserialize<FileUpload>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"No se pudo deserializar la respuesta: {ex.Message}");
            }
        }

        [HttpPost("PirEvidenceExternal")]
        public async Task<IActionResult> PirEvidenceExternal([FromForm] string path)
        {
            //string relativePath = Path.GetRelativePath(_appSettings.FilePath, path).Replace('\\', '/');
            path = path.Replace('/', '\\');
            var stream = await _httpClient.GetStreamAsync($"ServerFiles/PirEvidence/{Uri.EscapeDataString(path)}");

            string contentType = GetMimeType(path);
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
