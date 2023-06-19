using DigitalPIR.Server.DTOs;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Crmf;
using System.Net.Http.Headers;
using System.Text;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WhatsAppMessageController : ControllerBase
    {
        private readonly DatabaseContext context;

        public WhatsAppMessageController(DatabaseContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public async Task<ActionResult> SendMessage(string WhatsApp)
        {
            try
            {
                var httpClient = new HttpClient();
                var url = "https://graph.facebook.com/v17.0/103956492390867/messages";
                var accessToken = "YOUR_ACCESS_TOKEN";

                var jsonContent = new StringContent(WhatsApp, Encoding.UTF8, "application/json");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await httpClient.PostAsync(url, jsonContent);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine(responseContent);

                return Ok(WhatsApp);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}
