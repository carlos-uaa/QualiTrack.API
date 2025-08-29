using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ExternalCallsController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly AppSettings _appSettings;

        public ExternalCallsController(IOptions<AppSettings> appSettings)
        {
            HttpClientHandler handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://10.91.49.59:10204/"),
                //BaseAddress = new Uri("https://localhost:7226/"),
            };

            this._appSettings = appSettings.Value;
        }

        [HttpGet("DownloadFile")]
        public async Task<IActionResult> DownloadFile([FromQuery] int fileId, int pirId)
        {
            string localApiUrl = $"ServerFiles/GetFileById?fileId={fileId}&pirId={pirId}";

            var response = await _httpClient.GetAsync(localApiUrl);
            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                var reasonPhrase = response.ReasonPhrase; // Mensaje breve
                var errorContent = await response.Content.ReadAsStringAsync(); // Posible contenido del error

                return NotFound($"Error al obtener el archivo desde el servidor local. " +
                                $"Código: {statusCode}, Razón: {reasonPhrase}, Contenido: {errorContent}");
            }

            var stream = await response.Content.ReadAsStreamAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";
            var contentDisposition = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "archivo";

            Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");

            return File(stream, contentType, contentDisposition);
        }

        [HttpPost("UploadFromExternal")]
        public async Task<ActionResult<FileUpload>> UploadFromExternal(IFormFile file, [FromQuery] int pirId, [FromQuery] int type)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Archivo no proporcionado.");

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            using var content = new MultipartFormDataContent();
            var streamContent = new StreamContent(memoryStream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? "application/octet-stream");
            content.Add(streamContent, "file", file.FileName);

            var response = await _httpClient.PostAsync($"Files/UploadSupplierDocumentation?pirId={pirId}&type={type}", content);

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

        [HttpGet("PirVideoExternal")]
        public async Task<IActionResult> GetVideoFromExternal([FromQuery] string path)
        {
            try
            {
                string fullPath = Path.Combine(_appSettings.FilePath, "Resources");
                string absolutPath = Path.Combine(fullPath, path);

                var url = $"ServerFiles/PirVideo/{absolutPath}";
                var request = new HttpRequestMessage(HttpMethod.Get, url);

                // Reenviar el header Range si existe
                if (Request.Headers.ContainsKey("Range"))
                    request.Headers.Range = RangeHeaderValue.Parse(Request.Headers["Range"]);

                var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);

                if (!response.IsSuccessStatusCode)
                    return BadRequest("No se pudo obtener el video desde el servidor externo.");

                var stream = await response.Content.ReadAsStreamAsync();
                var contentType = GetVideoType(path);

                // Copiar headers importantes
                foreach (var header in response.Content.Headers)
                    Response.Headers[header.Key] = string.Join(",", header.Value);

                if (response.Content.Headers.Contains("Content-Range"))
                {
                    var contentRange = response.Content.Headers.GetValues("Content-Range").FirstOrDefault();
                    Response.Headers.TryAdd("Content-Range", contentRange);
                }

                if (response.Headers.Contains("Accept-Ranges"))
                {
                    var acceptRanges = response.Headers.GetValues("Accept-Ranges").FirstOrDefault();
                    Response.Headers.TryAdd("Accept-Ranges", acceptRanges);
                }

                return File(stream, "video/mp4", enableRangeProcessing: true);
            }
            catch (Exception ex)
            {
                return BadRequest("Error al obtener el video: " + ex.Message + "Inner: " + ex.InnerException);
            }
        }

        [HttpGet("PirVideoThumbnail")]
        public async Task<IActionResult> GetVideoThumbnail([FromQuery] string path)
        {
            try
            {
                var url = $"ServerFiles/PirVideoThumbnail?path={Uri.EscapeDataString(path)}";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return BadRequest("No se pudo obtener el thumbnail desde el servidor externo.");

                var base64 = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrEmpty(base64))
                    return NotFound();

                var commaIndex = base64.IndexOf(",");
                if (commaIndex >= 0)
                    base64 = base64.Substring(commaIndex + 1);

                var bytes = Convert.FromBase64String(base64);
                return File(bytes, "image/jpeg");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error al obtener thumbnail: {ex.Message}");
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

        [HttpPost("PirEvidenceExternal")]
        public async Task<IActionResult> PirEvidenceExternal([FromForm] string path)
        {
            try
            {
                path = path.Replace('/', '\\');
                var parameters = new
                {
                    path = path
                };
                var json = JsonSerializer.Serialize(parameters);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var stream = await _httpClient.PostAsync($"ServerFiles/PirEvidence/{path}", content);

                if (!stream.IsSuccessStatusCode)
                {
                    return BadRequest("No se pudo obtener la imagen.");
                }

                var streamByte = await stream.Content.ReadAsByteArrayAsync();
                var pathSplitted = path.Split('\\');
                string contentType = GetMimeType(pathSplitted.Last());

                Console.WriteLine(stream);
                return File(streamByte, contentType);
            }
            catch (Exception ex) 
            { 
                return BadRequest("El error es: " + ex.Message);
            }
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
