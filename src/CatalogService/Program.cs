var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
var app = builder.Build();

var products = new[]
{
    new Product(1, "Keyboard", 49.99m),
    new Product(2, "Monitor", 219.00m)
};

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/api/products", () => Results.Ok(products));
app.MapGet("/api/products/{id:int}", (int id) =>
    products.FirstOrDefault(p => p.Id == id) is { } product ? Results.Ok(product) : Results.NotFound());
app.Run();

record Product(int Id, string Name, decimal Price);
