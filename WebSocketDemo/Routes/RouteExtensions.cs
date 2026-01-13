using WebSocketDemo.Controllers;
using WebSocketDemo.Services;

namespace WebSocketDemo.Routes;

public static class RouteExtensions
{
    public static IServiceCollection AddWebSocketServices(this IServiceCollection services)
    {
        // Register services
        services.AddSingleton<IClientManager, ClientManager>();
        services.AddSingleton<IMessageService, MessageService>();

        // Register controllers
        services.AddSingleton<ICommandController, CommandController>();
        services.AddSingleton<IWebSocketController, WebSocketController>();

        return services;
    }

    public static WebApplication ConfigureWebSocketRoutes(this WebApplication app)
    {
        // Enable WebSocket middleware
        app.UseWebSockets();

        // Health check endpoint
        app.MapGet("/health", () => Results.Ok(new
        {
            status = "healthy",
            timestamp = DateTime.UtcNow
        }));

        // WebSocket endpoint
        app.Map("/ws", async context =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("WebSocket connection required");
                return;
            }

            var webSocket = await context.WebSockets.AcceptWebSocketAsync();
            var controller = context.RequestServices.GetRequiredService<IWebSocketController>();
            await controller.HandleConnectionAsync(webSocket);
        });

        return app;
    }
}
