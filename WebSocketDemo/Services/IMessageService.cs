using System.Net.WebSockets;
using WebSocketDemo.Models;

namespace WebSocketDemo.Services;

public interface IMessageService
{
    Task SendAsync(WebSocket socket, Message message);
    Task BroadcastAsync(Message message, string? excludeClientId = null);
    Task<string?> ReceiveAsync(WebSocket socket);
}
