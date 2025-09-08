using Employee_Management.Bussiness.Services.Implements;
using Employee_Management.Bussiness.Services.Interfaces;
using Employee_Management.Data.Database;
using Employee_Management.Data.Implements;
using Employee_Management.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Employee_Management.Bussiness.Infrastructure.AutoMapper;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Service(Bussiness) class configuration
builder.Services.AddScoped<IEmployeeService, EmployeeService>();    
// Repository(Data) class Configuration
builder.Services.AddScoped<IEmployeeRepo,EmployeeRepo>();
//Auto Mapper Extension configuration
builder.Services.AddAutoMapper(typeof(EmployeeMapperProfile));

// Loger Configuration 
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/logInformationFile-.txt", rollingInterval:RollingInterval.Day)
    .CreateLogger();

// SQL Server Database configuration
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
