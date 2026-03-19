using System.Text.Json;

using WebApiLab.API.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
var app = builder.Build();

string jsonFile = File.ReadAllText("./Resources/64KB.json");
var jsonData = JsonSerializer.Deserialize<List<Person>>(
jsonFile,
new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

app.MapGet("/people", () => jsonData)
.WithName("GetPeople")
//.WithOpenApi()
.Produces<List<Person>>(StatusCodes.Status200OK);

app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Run();

