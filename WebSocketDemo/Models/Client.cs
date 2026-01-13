using System.Net.WebSockets;

namespace WebSocketDemo.Models;

public class Client
{
    public string Id { get; set; } = string.Empty;
    public WebSocket Socket { get; set; } = null!;
    public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;

    public bool IsConnected => Socket.State == WebSocketState.Open;
}
