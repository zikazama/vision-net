using System.Net.WebSockets;
using WebSocketDemo.Models;

namespace WebSocketDemo.Services;

public interface IClientManager
{
    Client AddClient(WebSocket socket);
    void RemoveClient(string clientId);
    Client? GetClient(string clientId);
    IEnumerable<Client> GetAllClients();
    int ClientCount { get; }
}
