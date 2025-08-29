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
string serverPath = appSettings.DigitalPIRUrl.Replace("https://", "");
//Endpoint WebSocket para enviar el video
if(appSettings.Enviroment.IsSuppliersTarget)
{
    // Endpoint WebSocket para el cliente
    app.Map("/ws/proxy", async context =>
    {
        // Obtiene el nombre del archivo desde la query string
        var fileName = context.Request.Query["file"];

        // Construye la URL del servidor A
        var originUri = new Uri($"wss://{appSettings.DigitalPIRUrl.Replace("https://", "")}ws/video?file={fileName}");

        // Acepta la conexión WebSocket del cliente
        using var clientSocket = await context.WebSockets.AcceptWebSocketAsync();

        // Crea un WebSocket cliente para conectarse al servidor A
        using var originSocket = new ClientWebSocket();
        await originSocket.ConnectAsync(originUri, CancellationToken.None);

        var buffer = new byte[64 * 1024];

        // Bucle para recibir fragmentos del servidor A y reenviarlos al cliente
        while (originSocket.State == WebSocketState.Open)
        {
            var result = await originSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

            // Reenvía el fragmento al cliente
            await clientSocket.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count), WebSocketMessageType.Binary, result.EndOfMessage, CancellationToken.None);

            // Si el servidor A envía un mensaje vacío, se termina la transmisión
            if (result.EndOfMessage && result.Count == 0)
                break;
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

        // Verifica si el archivo existe
        if (!File.Exists(path))
        {
            context.Response.StatusCode = 404;
            return;
        }

        // Acepta la conexión WebSocket
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();

        // Envía el video por fragmentos
        await SendVideoChunksAsync(webSocket, path);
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