namespace RestApiDemo.Routes;

public static class RouteExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Add Controllers
        services.AddControllers();

        // Add API Explorer for documentation
        services.AddEndpointsApiExplorer();

        // Add Services (Dependency Injection)
        services.AddSingleton<Services.IItemService, Services.ItemService>();

        return services;
    }

    public static WebApplication ConfigureRoutes(this WebApplication app)
    {
        // Development exception page
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        // Use routing
        app.UseRouting();

        // Map controllers
        app.MapControllers();

        return app;
    }
}
