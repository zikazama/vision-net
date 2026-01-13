using System.Collections.Concurrent;
using System.Net.WebSockets;
using WebSocketDemo.Models;

namespace WebSocketDemo.Services;

public class ClientManager : IClientManager
{
    private readonly ConcurrentDictionary<string, Client> _clients = new();

    public int ClientCount => _clients.Count;

    public Client AddClient(WebSocket socket)
    {
        var client = new Client
        {
            Id = GenerateClientId(),
            Socket = socket,
            ConnectedAt = DateTime.UtcNow
        };

        _clients.TryAdd(client.Id, client);
        return client;
    }

    public void RemoveClient(string clientId)
    {
        _clients.TryRemove(clientId, out _);
    }

    public Client? GetClient(string clientId)
    {
        _clients.TryGetValue(clientId, out var client);
        return client;
    }

    public IEnumerable<Client> GetAllClients()
    {
        return _clients.Values.Where(c => c.IsConnected);
    }

    private static string GenerateClientId()
    {
        return Guid.NewGuid().ToString("N")[..8];
    }
}
