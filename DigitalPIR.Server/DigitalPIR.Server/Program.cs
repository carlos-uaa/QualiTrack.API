using DigitalPIR.Server;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddControllers();
builder.Services.AddControllers().AddJsonOptions(x =>
                x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 1073741824;
});

//builder.Services.AddCors(
//    p => {
//        p.AddPolicy(
//            "CORSPolicyDev",
//            build => { build.WithOrigins("https://*:7225/")
//                .SetIsOriginAllowedToAllowWildcardSubdomains()
//                .AllowAnyOrigin()
//                .AllowAnyMethod()
//                .AllowAnyHeader(); }
//        );
//        p.AddPolicy(
//            "CORSPolicy",
//            build => { build.WithOrigins("").AllowAnyMethod().AllowAnyHeader(); }
//        );
//    }
//);

builder.Services.AddDbContext<DatabaseContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

//Add Cors
builder.Services.AddCors(policy => {

    policy.AddPolicy("Cors", builder =>
      builder.WithOrigins("https://*:10204/")
        .SetIsOriginAllowedToAllowWildcardSubdomains()
        .AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
 );

});

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    context.Database.Migrate();
}


app.UseCors("Cors");

//Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

//app.UseHttpsRedirection();

//app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
