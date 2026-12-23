using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();

var orders = new ConcurrentDictionary<Guid, Order>();

app.MapGet("/health", () => Results.Ok(new { service = "ordering", status = "healthy" }));
app.MapGet("/api/orders", () => Results.Ok(orders.Values));

app.MapPost("/api/orders", (CreateOrderRequest request) =>
{
    if (request.Lines is null || request.Lines.Count == 0 ||
        request.Lines.Any(x => string.IsNullOrWhiteSpace(x.Sku) || x.Quantity <= 0))
        return Results.BadRequest(new { error = "At least one valid order line is required." });

    var order = new Order(Guid.NewGuid(), request.Lines, "Pending", DateTimeOffset.UtcNow);
    orders[order.Id] = order;
    return Results.Created($"/api/orders/{order.Id}", order);
});

app.Run();

public sealed record OrderLine(string Sku, int Quantity);
public sealed record CreateOrderRequest(IReadOnlyList<OrderLine>? Lines);
public sealed record Order(Guid Id, IReadOnlyList<OrderLine> Lines, string Status, DateTimeOffset CreatedAtUtc);
