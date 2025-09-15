using System.Net.WebSockets;
using System.Text;

namespace DigitalPIR.Server.Services.BackgroundServices
{
    public class WebSocketTriggerService
    {
        private readonly ILogger<WebSocketTriggerService> _logger;

        public WebSocketTriggerService(ILogger<WebSocketTriggerService> logger)
        {
            _logger = logger;
        }

        public async Task TriggerAsync(string controlNumber)
        {
            try
            {
                // La URL del mismo servidor (puede ser localhost o el host productivo)
                //Local
                //var wsUrl = $"wss://http://localhost:10204/ws/trigger-envio/{controlNumber}"; //Asegurarse de que apunte al endpoint correcto (El endpoint local de program.cs en este mismo servidor)
                //Testing
                var wsUrl = $"wss://http://10.91.49.59:10204/ws/trigger-envio/{controlNumber}"; //Asegurarse de que apunte al endpoint correcto (El endpoint local de program.cs en este mismo servidor)
                //Prod
                //var wsUrl = $"wss://http://10.91.49.59:10203/ws/trigger-envio/{controlNumber}"; //Asegurarse de que apunte al endpoint correcto (El endpoint local de program.cs en este mismo servidor)

                using var client = new ClientWebSocket();
                client.Options.RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true;
                await client.ConnectAsync(new Uri(wsUrl), CancellationToken.None);

                _logger.LogInformation("Conecting the WebSocket with the PirDirectory={ControlNumber}", controlNumber);

                // Mensaje inicial al WebSocket
                var buffer = Encoding.UTF8.GetBytes($"start");
                await client.SendAsync(buffer, WebSocketMessageType.Text, true, CancellationToken.None);

                // Solo se dispara el trigger y salimos
                await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disparando WebSocket para {ControlNumber}", controlNumber);
            }
        }
    }

}
