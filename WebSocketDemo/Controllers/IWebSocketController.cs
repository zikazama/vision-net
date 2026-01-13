using System.Net.WebSockets;

namespace WebSocketDemo.Controllers;

public interface IWebSocketController
{
    Task HandleConnectionAsync(WebSocket socket);
}
