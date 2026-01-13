using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using WebSocketDemo.Models;

namespace WebSocketDemo.Services;

public class MessageService : IMessageService
{
    private readonly IClientManager _clientManager;
    private readonly JsonSerializerOptions _jsonOptions;

    public MessageService(IClientManager clientManager)
    {
        _clientManager = clientManager;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task SendAsync(WebSocket socket, Message message)
    {
        if (socket.State != WebSocketState.Open)
            return;

        var json = JsonSerializer.Serialize(message, _jsonOptions);
        var bytes = Encoding.UTF8.GetBytes(json);

        await socket.SendAsync(
            bytes,
            WebSocketMessageType.Text,
            true,
            CancellationToken.None
        );
    }

    public async Task BroadcastAsync(Message message, string? excludeClientId = null)
    {
        var clients = _clientManager.GetAllClients()
            .Where(c => c.Id != excludeClientId);

        var tasks = clients.Select(c => SendAsync(c.Socket, message));
        await Task.WhenAll(tasks);
    }

    public async Task<string?> ReceiveAsync(WebSocket socket)
    {
        var buffer = new byte[4096];

        var result = await socket.ReceiveAsync(buffer, CancellationToken.None);

        if (result.MessageType == WebSocketMessageType.Close)
        {
            await socket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Closed by client",
                CancellationToken.None
            );
            return null;
        }

        if (result.MessageType == WebSocketMessageType.Text)
        {
            return Encoding.UTF8.GetString(buffer, 0, result.Count);
        }

        return null;
    }
}
