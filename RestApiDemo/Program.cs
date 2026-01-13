using RestApiDemo.Routes;

var builder = WebApplication.CreateBuilder(args);

// Add services using extension method
builder.Services.AddApplicationServices();

var app = builder.Build();

// Configure routes using extension method
app.ConfigureRoutes();

// Display startup info
Console.WriteLine("===========================================");
Console.WriteLine("  REST API Demo - Running on port 5000");
Console.WriteLine("===========================================");
Console.WriteLine("");
Console.WriteLine("Endpoints:");
Console.WriteLine("  GET    /health           - Health check");
Console.WriteLine("  GET    /api/items        - Get all items");
Console.WriteLine("  GET    /api/items/{id}   - Get item by ID");
Console.WriteLine("  POST   /api/items        - Create item");
Console.WriteLine("  PUT    /api/items/{id}   - Update item");
Console.WriteLine("  DELETE /api/items/{id}   - Delete item");
Console.WriteLine("");
Console.WriteLine("===========================================");

app.Run();
