using WebSocketDemo.Models;

namespace WebSocketDemo.Controllers;

public interface ICommandController
{
    Task<Message> ExecuteAsync(string clientId, string command);
}
