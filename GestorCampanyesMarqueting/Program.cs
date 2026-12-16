using GestorCampanyesMarqueting.Data;
using GestorCampanyesMarqueting.Exceptions;
using GestorCampanyesMarqueting.Repositoris;
using GestorCampanyesMarqueting.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Controladors: els estats es mostren en majúscules (ESBORRANY, ACTIVA...)
builder.Services.AddControllers().AddJsonOptions(opcions =>
    opcions.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)));

builder.Services.ConfigureHttpJsonOptions(opcions =>
    opcions.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)));

builder.Services.AddOpenApi();


// Base de dades SQLite en memòria
const string cadenaConnexio = "Data Source=campanyes;Mode=Memory;Cache=Shared";

// Aquesta connexió es manté oberta: si es tanca, s'esborren les dades
var connexio = new SqliteConnection(cadenaConnexio);
connexio.Open();
builder.Services.AddSingleton(connexio);

builder.Services.AddDbContext<CampanyesDbContext>(opcions =>
    opcions.UseSqlite(cadenaConnexio));
// Afegim el repositori de campanyes
builder.Services.AddScoped<ICampanyaRepository, CampanyaRepository>();
// Afegim el gestor d'excepcions global
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GestorExcepcionsGlobal>();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICampanyaService, CampanyaService>();

var app = builder.Build();

app.UseExceptionHandler();

// Crea les taules en arrencar
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CampanyesDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Mi API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();