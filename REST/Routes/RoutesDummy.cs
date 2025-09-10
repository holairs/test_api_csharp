using REST.Componentes;
using REST.Data;
using REST.Componentes;

namespace REST.Routes;

public static class RoutesDummy
{
    public static void MapWeatherRoutes(this WebApplication app)
    {
        var summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        app.MapGet("/items", () =>
            {
                var forecast = Enumerable.Range(1, 5).Select(index =>
                        new WeatherForecast
                        (
                            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                            Random.Shared.Next(-20, 55),
                            summaries[Random.Shared.Next(summaries.Length)]
                        ))
                    .ToArray();
                return forecast;
            })
            .WithName("GetWeatherForecast");

        app.MapGet("/hola", () =>
            {
                var saludo = "Hola";

                var resultado = saludo;
                return resultado;
            })
            .WithName("Saludo");

        app.MapGet("/usuarios", (ApiDbContext db) =>
            {
                var usuarios = db.Usuarios.ToList();
                return usuarios;
            })
            .WithName("GetUsuarios");
    }
}

// Mueve la clase 'record' a este archivo.
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}