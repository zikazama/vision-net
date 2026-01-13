using WebSocketDemo.Routes;

var builder = WebApplication.CreateBuilder(args);

// Add WebSocket services using extension method
builder.Services.AddWebSocketServices();

var app = builder.Build();

// Configure WebSocket routes using extension method
app.ConfigureWebSocketRoutes();

// Display startup info
Console.WriteLine("===========================================");
Console.WriteLine("  WebSocket Demo - Running on port 5001");
Console.WriteLine("===========================================");
Console.WriteLine("");
Console.WriteLine("Endpoints:");
Console.WriteLine("  GET /health    - Health check");
Console.WriteLine("  WS  /ws        - WebSocket endpoint");
Console.WriteLine("");
Console.WriteLine("Commands:");
Console.WriteLine("  /help   - Show available commands");
Console.WriteLine("  /list   - List connected clients");
Console.WriteLine("  /echo   - Echo message back");
Console.WriteLine("  /time   - Show server time");
Console.WriteLine("  /whoami - Show your client info");
Console.WriteLine("");
Console.WriteLine("===========================================");

app.Run();
