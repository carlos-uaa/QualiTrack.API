using DigitalPIR.Server.Configurations;
using FFMpegCore;
using Microsoft.Extensions.Options;
using System.Net.WebSockets;
using System.Text;

namespace DigitalPIR.Server
{
    public class VideoSender
    {
        private readonly AppSettings _appSettings;
        public VideoSender(AppSettings appSettings)
        {
            _appSettings = appSettings;
        }
        //folderPathRoot es la ruta raiz de los videos de todas las PIRS
        //directoryName es el nombre de la carpeta que contiene los videos de una PIR en especifico
        public async Task SendVideosToServerBAsync(string wsUrl, string folderPathRoot, string directoryName)
        {
            using var socket = new ClientWebSocket();
            socket.Options.RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true;
            await socket.ConnectAsync(new Uri(wsUrl), CancellationToken.None);

            var PIRVideosPath = Path.Combine(folderPathRoot, directoryName);

            var videoFiles = Directory.GetFiles(PIRVideosPath)
                                      .Where(f => new[] { ".mp4" }.Contains(Path.GetExtension(f).ToLower()));

            foreach (var filePath in videoFiles)
            {
                var fileName = Path.GetFileName(filePath);
                string outputFileName = Path.GetFileNameWithoutExtension(fileName) + "_compressed.mp4";
                var outputPath = Path.Combine(_appSettings.FFMpegPath, "Temp", outputFileName);



                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                // Ruta de salida

                // Crear carpeta de salida si no existe
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Comprimir usando FFMpegCore
                FFMpegCore.FFMpegArguments
                    .FromFileInput(filePath)
                    .OutputToFile(outputPath, overwrite: true, options => options
                        .WithCustomArgument("-preset ultrafast")
                        .WithVideoCodec(FFMpegCore.Enums.VideoCodec.LibX264)
                        .WithConstantRateFactor(28)
                        .WithAudioCodec(FFMpegCore.Enums.AudioCodec.Aac)
                        .WithFastStart()
                    )
                    .NotifyOnProgress(progress => Console.WriteLine($"Progreso: {progress}"))

                    .ProcessSynchronously();

                stopwatch.Stop();

                var fileNameBytes = Encoding.UTF8.GetBytes(Path.Combine(directoryName, fileName));

                // 1. Enviar nombre del archivo
                await socket.SendAsync(new ArraySegment<byte>(fileNameBytes), WebSocketMessageType.Text, true, CancellationToken.None);

                // 2. Enviar contenido binario del archivo comprimido
                using var fs = File.OpenRead(outputPath);
                var buffer = new byte[8192];
                int bytesRead;

                while ((bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await socket.SendAsync(new ArraySegment<byte>(buffer, 0, bytesRead), WebSocketMessageType.Binary, false, CancellationToken.None);
                }

                // 3. Señal de fin de archivo
                await socket.SendAsync(new ArraySegment<byte>(Array.Empty<byte>()), WebSocketMessageType.Binary, true, CancellationToken.None);
            }

            await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Transferencia completa", CancellationToken.None);
        }
    }
}
