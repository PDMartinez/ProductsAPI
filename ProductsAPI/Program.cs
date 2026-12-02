using ProductsAPI.Domain;
using ProductsAPI.Domain.Products;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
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


app.MapGet("/test-product-invalid", () =>
{
    try
    {
        Product product = Product.Create(
            "Teclado mecánico",
            "Teclado RGB",
            -100m,
            20,
            DateTime.UtcNow
        );

        // Todavía está en memoria.
        //IproductRepository.Add(product);

        // Aquí se persiste en PostgreSQL.
        //await _unitOfWork.SaveChangesAsync(ct);

        return Results.Ok(product);
    }
    catch (DomainException ex)
    {
        return Results.BadRequest(new
        {
            Error = ex.Message
        });
    }
});


app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
