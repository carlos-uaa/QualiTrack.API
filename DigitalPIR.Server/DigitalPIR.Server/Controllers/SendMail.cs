using DigitalPIR.Server.DTOs;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MailKit.Net.Smtp;

namespace DigitalPIR.Server.Controllers
{
    [ApiController]
    [Route("controller")]
    public class SendMail : ControllerBase
    {
        private readonly EmailConfiguration _emailConfiguration;

        public SendMail (EmailConfiguration emailConfiguration)
        {
            this._emailConfiguration = emailConfiguration;
        }

        [HttpGet("SendEmail")]
        public async Task<ActionResult> SendEmail(string correo)
        {
            var emailMessage = new MimeMessage();
            var client = new SmtpClient();

            try
            {

                emailMessage.From.Add(MailboxAddress.Parse(_emailConfiguration.UserName));
                emailMessage.To.Add(MailboxAddress.Parse(correo));
                emailMessage.Subject = "DigitalPIR@no-reply.com";
                emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = "Este es un correo de ejemplo y por cierto Gwen Besto Waifu" };
                client.Connect(_emailConfiguration.SmtpServer, 25, SecureSocketOptions.None);
                client.Send(emailMessage);
                client.Disconnect(true);
                client.Dispose();

                return Ok("Mensaje Correcto");

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Connection failed: {ex.Message} \n {ex.StackTrace}");
            }

        }
    }
}
