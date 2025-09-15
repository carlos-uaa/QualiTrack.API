using DigitalPIR.Server.Configurations;
using Microsoft.Extensions.Options;
using System.Net.WebSockets;
using System.Text;

namespace DigitalPIR.Server
{
    public class VideoReceiver
    {
        public async Task ReceiveVideosAsync(WebSocket socket, string saveFolder)
        {
            var buffer = new byte[8192];
            MemoryStream fileStream = null;
            string currentFileName = null;

            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                //recibe el nombre del video
                if (result.MessageType == WebSocketMessageType.Text)
                {
                    currentFileName = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    fileStream = new MemoryStream();

                    //validamos que la carpeta exista si no, se crea (como es la primera vez ya que es una precarga lo mas probable es que no exista)
                    if (!Directory.Exists(Path.Combine(saveFolder, currentFileName.Split("\\")[0])))
                    {
                        Directory.CreateDirectory(Path.Combine(saveFolder, currentFileName.Split("\\")[0]));
                    }
                }
                //recibe el contenido del video
                else if (result.MessageType == WebSocketMessageType.Binary)
                {
                    if (fileStream == null) continue;

                    if (result.Count > 0)
                        fileStream.Write(buffer, 0, result.Count);

                    if (result.EndOfMessage && currentFileName != null)
                    {
                        var path = Path.Combine(saveFolder, currentFileName);
                        await File.WriteAllBytesAsync(path, fileStream.ToArray());
                        fileStream.Dispose();
                        fileStream = null;
                        currentFileName = null;
                    }
                }
            }
        }

    }
}
