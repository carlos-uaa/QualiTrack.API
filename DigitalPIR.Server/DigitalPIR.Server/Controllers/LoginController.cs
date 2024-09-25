using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Plugins;
using System.Net;
using System.Text;
using System.Text.Json;
using DigitalPIR.Server.DTOs.ADUser;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("login")]
    public class LoginController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public LoginController()
        {
            //Prod
            //_httpClient = new HttpClient { BaseAddress = new Uri("http://10.91.116.212:4251/") };


            //Dev
            _httpClient = new HttpClient { BaseAddress = new Uri("http://10.91.49.9:4251/") };
        }

        [HttpPost]
        public async Task<IActionResult> Login(Credentials user)
        {
            var data = new
            {
                username = user.LoginName,
                password = user.Password
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("", content);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return BadRequest();
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();


                return Ok(result.response);
            }
            catch (Exception ex)
            {

                return StatusCode(500);
            }
        }
    }

    public class Credentials
    {
        public string LoginName { get; set; }
        public string Password { get; set; }
    }
}
