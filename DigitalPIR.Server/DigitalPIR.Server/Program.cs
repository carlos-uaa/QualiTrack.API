using DigitalPIR.Server;
using DigitalPIR.Server.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using DigitalPIR.Server.Services.DirectoryService;
using DigitalPIR.Server.Services.Notifications;
using DigitalPIR.Server.Services.DatabaseFactory;
using System.Text;
using DigitalPIR.Server.Configurations;
using Microsoft.Extensions.Options;
using System.Configuration;
using FFMpegCore;
using System.Net.WebSockets;
using DigitalPIR.Server.Services.BackgroundServices;
using DigitalPIR.Server.Services.EmailService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddControllers();

//Add Cors
builder.Services.AddCors(policy => {
    policy.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowedToAllowWildcardSubdomains();
    });
});

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true); 
if (builder.Environment.IsDevelopment()) 
{ 
    builder.Configuration.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true); 
}
var appSettingsSection = builder.Configuration.GetSection("AppSettings");
var appSettings = appSettingsSection.Get<AppSettings>();

builder.Services.Configure<AppSettings>(appSettingsSection);

//Prod
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://10.91.49.59:10204/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });
builder.Services.AddHttpClient("COMPASAPI", client =>
{
    client.BaseAddress = new Uri("https://10.91.49.59:10204/");
    //client.BaseAddress = new Uri("https://localhost:7226/");
    client.Timeout = Timeout.InfiniteTimeSpan;
});

//Dev
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:10017/"), Timeout = TimeSpan.FromMilliseconds(Timeout.Infinite) });

builder.Services.AddControllers().AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Environment
var envConfig = builder.Configuration.GetSection("Environment").Get<EnvironmentConfiguration>();
builder.Services.AddSingleton(envConfig);

//mail
var emailConfig = builder.Configuration
        .GetSection("EmailConfiguration")
        .Get<EmailConfiguration>();
builder.Services.AddSingleton(emailConfig);

builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 1073741824;
    options.MaxRequestBodyBufferSize = 1073741824;
});

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 1073741824;
});

if(appSettings.Enviroment.IsSuppliersTarget)
{
    builder.Services.AddHttpClient();
    //builder.Services.AddHostedService<DailyCleanupService>();
}
else
// Declare Singleton for WebSocketTriggerService
    builder.Services.AddSingleton<WebSocketTriggerService>();

builder.Services.AddDbContext<DatabaseContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
}, ServiceLifetime.Scoped, ServiceLifetime.Singleton);

builder.Services.AddDbContextFactory<DatabaseContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
}, ServiceLifetime.Singleton);

builder.Services.AddSingleton<ContextFactory>();

builder.Services.createDirectories(builder.Environment);
builder.Services.AddSingleton<INotificationService, NotificationService>(sp =>
{
    var scopeFactory = sp.GetRequiredService<ContextFactory>();
    var config = sp.GetRequiredService<EmailConfiguration>();
    var appSettings = sp.GetRequiredService<IOptions<AppSettings>>();
    return new NotificationService(scopeFactory, config, appSettings);
});

builder.Services.AddScoped<IEmailService, EmailService>();

//Configuracion para el FFmpeg que se usar'a para comprimir archivos
var ffmpegPath = builder.Configuration.GetSection("AppSettings:FFMpegPath").Value;
GlobalFFOptions.Configure(new FFOptions
{
    BinaryFolder = Path.Combine(ffmpegPath, "bin"), // Donde están ffmpeg.exe y ffprobe.exe
    TemporaryFilesFolder = Path.Combine(ffmpegPath, "Temp") // Opcional: carpeta para archivos temporales
});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    context.Database.Migrate();

    var myService = scope.ServiceProvider.GetRequiredService<INotificationService>();
    myService.StartTimer();
}


//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// uso de websockets para mandar un video
app.UseWebSockets();
//Endpoint WebSocket para enviar el video
if(appSettings.Enviroment.IsSuppliersTarget)
{
    // Endpoint WebSocket para el cliente
    app.Map("/ws/proxy", async context =>
    {
        // Obtiene el nombre del archivo desde la query string
        var fileName = context.Request.Query["file"];

        // Construye la URL del servidor A
        var originUri = new Uri($"wss://{appSettings.DigitalPIRUrl.Replace("https://", "")}ws/video?file={fileName}"); //checar como recibe fileName para poder hacer el split del directorio y nombre del video

        // Acepta la conexión WebSocket del cliente
        using var clientSocket = await context.WebSockets.AcceptWebSocketAsync();

        // Ruta de la carpeta temporal para guardar los videos
        fileName.ToString();
        var fileDirectory = fileName.ToString().Split('/')[0];
        var folderPath = Path.Combine("D:\\DigitalPIR_Files_Temp", fileDirectory);

        //validamos si el video existe junto con su carpeta
        if (File.Exists(Path.Combine(folderPath, fileName.ToString().Split('/')[1])))
        {
            //si el video existe mandamos el video al cliente mediante chunks
            // Envía el video por fragmentos
            await SendVideoChunksAsync(clientSocket, Path.Combine(folderPath, fileName.ToString().Split('/')[1]));
            await clientSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Video sent", CancellationToken.None);
        }
        else
        {
            //validamos que exista la carpeta si no la creamos
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            //si no existe el video lo recibimos del servidor A y lo guardamos en la carpeta temporal
            // Crea un WebSocket cliente para conectarse al servidor A
            using var originSocket = new ClientWebSocket();
            originSocket.Options.RemoteCertificateValidationCallback = (sender, cert, chain, errors) => true;
            await originSocket.ConnectAsync(originUri, CancellationToken.None);

            var buffer = new byte[64 * 1024];
            // Abre el archivo para escritura binaria
            await using var fileStream = new FileStream(Path.Combine(folderPath, fileName.ToString().Split('/')[1]), FileMode.Create, FileAccess.Write, FileShare.None);

            while (originSocket.State == WebSocketState.Open)
            {
                var result = await originSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                // Escribe el fragmento recibido en el archivo
                await fileStream.WriteAsync(buffer.AsMemory(0, result.Count), CancellationToken.None);

                if (result.EndOfMessage && result.Count == 0)
                    break;
            }
            fileStream.Close();
            // Envía el video por fragmentos al cliente
            await SendVideoChunksAsync(clientSocket, Path.Combine(folderPath, fileName.ToString().Split('/')[1]));
            await clientSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Video sent", CancellationToken.None);
            await originSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);

        }

    });

    //endpoint socket para recibir los videos de las PIRs
    app.Map("/ws/recibir-videos", async context =>
    {
        if (context.WebSockets.IsWebSocketRequest)
        {
            using var socket = await context.WebSockets.AcceptWebSocketAsync();
            var receiver = new VideoReceiver();
            // Prod
             var destino = "D:\\DigitalPIR_Files_Temp";
            //Local
            //var destino = "C:\\Users\\carlo\\source\\repos\\DigitalPIR_Files\\DownloadedVideosTesting";

            await receiver.ReceiveVideosAsync(socket, destino);
        }
        else
        {
            context.Response.StatusCode = 400;
        }
    });
}
else
{
    app.Map("/ws/video", async context =>
    {
        // Obtiene el nombre del archivo desde la query string (?file=sample.mp4)
        var fileName = context.Request.Query["file"];
        var path = Path.Combine($"{appSettings.FilePath}\\Resources", fileName);
        string outputPath = string.Empty;
        // Acepta la conexión WebSocket
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

        // Verifica si el archivo existe
        if (!File.Exists(path))
        {
            context.Response.StatusCode = 404;
            return;
        }
        else
        {
           
            string outputFileName = Path.GetFileNameWithoutExtension(path) + "_compressed.mp4";
            outputPath = Path.Combine(appSettings.FFMpegPath, "Temp", outputFileName);//cambiar C:\\Tools\\FFMpeg\\Compressed por la ruta que debe ser 
            //validamos si el archivo comprimido ya existe para no volver a comprimirlo
            if (File.Exists(outputPath))
            {

                // Envía el video por fragmentos
                await SendVideoChunksAsync(webSocket, outputPath);
                await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
                //return;
            }
            else
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                // Ruta de salida

                // Crear carpeta de salida si no existe
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Comprimir usando FFMpegCore
                FFMpegCore.FFMpegArguments
                    .FromFileInput(path)
                    .OutputToFile(outputPath, overwrite: true, options => options
                        .WithVideoCodec(FFMpegCore.Enums.VideoCodec.LibX264)
                        .WithConstantRateFactor(28)
                        .WithAudioCodec(FFMpegCore.Enums.AudioCodec.Aac)
                        .WithFastStart()
                    )
                    .NotifyOnProgress(progress => Console.WriteLine($"Progreso: {progress}"))

                    .ProcessSynchronously();

                stopwatch.Stop();
            }

            // Envía el video por fragmentos
            await SendVideoChunksAsync(webSocket, outputPath);
            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
        }
    });


    //endpoint socket para la precarga de los videos
    app.Map("/ws/trigger-envio/{pirDirectory}", async (HttpContext context, string pirDirectory) =>
    {
        if (context.WebSockets.IsWebSocketRequest)
        {
            var directoryName = pirDirectory;//el nombre de la carpeta que contiene los videos de la PIR
            using var clientSocket = await context.WebSockets.AcceptWebSocketAsync();

            // mensaje de activacion para iniciar el envio
            var buffer = new byte[1024];
            var result = await clientSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            var trigger = Encoding.UTF8.GetString(buffer, 0, result.Count);

            if (trigger == "start")
            {
                var sender = new VideoSender(appSettings);
                //Prod:
                var wsUrlB = "wss://ec2amaz-s74pd8m.compas-mexico.com:10301/ws/recibir-videos"; // URL de B (cambiar de ser necesario)
                //Local:
                //var wsUrlB = $"wss://{appSettings.DigitalPIRUrl.Replace("https://", "")}ws/recibir-videos"; // URL de B (cambiar de ser necesario)
                var folderPathRoot = $"{appSettings.FilePath}\\Resources";// Ruta raiz donde se encuentran las carpetas de las PIRS

                await sender.SendVideosToServerBAsync(wsUrlB, folderPathRoot, directoryName);

                var confirmacion = Encoding.UTF8.GetBytes("Transferencia completada");
                await clientSocket.SendAsync(new ArraySegment<byte>(confirmacion), WebSocketMessageType.Text, true, CancellationToken.None);
            }

            await clientSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Cierre solicitado", CancellationToken.None);
        }
        else
        {
            context.Response.StatusCode = 400;
        }
    });
}

app.UseCors();

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseStaticFiles();

//app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();

//Metodo que envia el video en fragmentos Sin Proxy
async Task SendVideoChunksAsync(WebSocket socket, string filePath)
{
    const int bufferSize = 64 * 1024; // Tamaño de cada fragmento (64KB)
    byte[] buffer = new byte[bufferSize];

    using var stream = File.OpenRead(filePath);
    int bytesRead;

    while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
    {
        var segment = new ArraySegment<byte>(buffer, 0, bytesRead);

        // Envía el fragmento al cliente
        await socket.SendAsync(segment, WebSocketMessageType.Binary, endOfMessage: true, CancellationToken.None);
    }

    // Envía un mensaje vacío para indicar fin de transmisión
    await socket.SendAsync(ArraySegment<byte>.Empty, WebSocketMessageType.Binary, endOfMessage: true, CancellationToken.None);
}