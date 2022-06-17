using EBSU_API;
using EBSU_API.Helpers;
using EBSU_API.Models;
using EBSUStandardLibrary.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("\\\\web02\\resources.ebsu.ca\\MIC\\sharedsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"\\\\web02\\resources.ebsu.ca\\MIC\\sharedsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true).AddJsonFile("sharedsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"sharedsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

builder.Services.Configure<AppSettings>(builder.Configuration)
    .AddSingleton(sp => sp.GetRequiredService<IOptions<AppSettings>>().Value);
builder.Services.AddDbContext<SapContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("EBSU_API")));
builder.Services.AddDbContext<DWHContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DATA_WAREHOUSE")));
// Add services to the container.
ProgramServices.Add(builder);


builder.Services.AddControllers();
builder.Services.AddMvc();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseDeveloperExceptionPage();

app.MapControllers();

app.Run();





