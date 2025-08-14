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

app.UseCors();

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseStaticFiles();

//app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
