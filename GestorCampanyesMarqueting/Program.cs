using System.Text.Json;
using System.Text.Json.Serialization;
using GestorCampanyesMarqueting.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controladors: els estats es mostren en majúscules (ESBORRANY, ACTIVA...)
builder.Services.AddControllers().AddJsonOptions(opcions =>
    opcions.JsonSerializerOptions.Converters.Add(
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

var app = builder.Build();

// Crea les taules en arrencar
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CampanyesDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();