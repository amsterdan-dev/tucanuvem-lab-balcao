using Shop.Domain.Catalog;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
Product[] products =
[
    new() { Id = 1, Name = ".NET Bot Black Sweatshirt", Description = "Moletom", Category = "Moletom",
        Brand = ".NET", Image = "/catalog/1.png", Price = 19.50m, Available = 20 },
    new() { Id = 2, Name = ".NET Black & White Mug", Description = "Caneca", Category = "Caneca",
        Brand = ".NET", Image = "/catalog/2.png", Price = 8.50m, Available = 20 }
];

app.MapGet("/health/live", () => TypedResults.Ok(new { status = "ok" }));
app.MapGet("/api/catalog", () => TypedResults.Ok(products));
app.Run();
