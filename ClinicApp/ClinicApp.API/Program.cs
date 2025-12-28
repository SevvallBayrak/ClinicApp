using ClinicApp.Persistence.Context;
using ClinicApp.Application.Interfaces;
using ClinicApp.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using ClinicApp.Persistence.Services;
using ClinicApp.Application.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ClinicAppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()  // Tüm sitelerden gelen isteklere izin ver
              .AllowAnyHeader()  // Tüm başlıklara (header) izin ver
              .AllowAnyMethod(); // Tüm metodlara (GET, POST, PUT, DELETE) izin ver
    });
});

#region  Ioc Container 

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped<IClinicAppService, ClinicAppService>();

builder.Services.AddScoped<IClinicRepository, ClinicRepository>();

#endregion


builder.Services.AddControllers()
    .AddJsonOptions(x =>
        x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();