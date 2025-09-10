// Archivo: Program.cs

using Microsoft.EntityFrameworkCore; // ¡Necesitas esta referencia!
using REST.Data; // Y esta, para tu DbContext
using REST.Routes;

var builder = WebApplication.CreateBuilder(args);

// Obtener la cadena de conexión desde appsettings.json
var connectionString = builder.Configuration.GetConnectionString("ApiDbConnectionString");

// Agrega el servicio de Entity Framework Core (el ORM)
builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapWeatherRoutes();

app.Run();

