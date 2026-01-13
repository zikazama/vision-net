using WebSocketDemo.Models;
using WebSocketDemo.Services;

namespace WebSocketDemo.Controllers;

public class CommandController : ICommandController
{
    private readonly IClientManager _clientManager;

    public CommandController(IClientManager clientManager)
    {
        _clientManager = clientManager;
    }

    public Task<Message> ExecuteAsync(string clientId, string command)
    {
        var parts = command.Split(' ', 2);
        var cmd = parts[0].ToLower();
        var args = parts.Length > 1 ? parts[1] : string.Empty;

        var message = cmd switch
        {
            "/help" => HandleHelp(),
            "/list" => HandleList(),
            "/echo" => HandleEcho(args),
            "/time" => HandleTime(),
            "/whoami" => HandleWhoami(clientId),
            _ => HandleUnknown(cmd)
        };

        return Task.FromResult(message);
    }

    private Message HandleHelp()
    {
        var helpText = """
            Available commands:
            /help   - Show this help message
            /list   - List all connected clients
            /echo   - Echo your message back
            /time   - Show server time
            /whoami - Show your client ID
            """;
        return Message.System(helpText);
    }

    private Message HandleList()
    {
        var clients = _clientManager.GetAllClients();
        var clientList = string.Join(", ", clients.Select(c => c.Id));
        return Message.System($"Connected clients ({_clientManager.ClientCount}): {clientList}");
    }

    private Message HandleEcho(string text)
    {
        return Message.Echo(string.IsNullOrEmpty(text) ? "(empty)" : text);
    }

    private Message HandleTime()
    {
        var time = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        return Message.System($"Server time: {time} UTC");
    }

    private Message HandleWhoami(string clientId)
    {
        var client = _clientManager.GetClient(clientId);
        if (client == null)
            return Message.System("Client not found");

        var connectedFor = DateTime.UtcNow - client.ConnectedAt;
        return Message.System($"You are {clientId}, connected for {connectedFor.TotalSeconds:F0} seconds");
    }

    private Message HandleUnknown(string cmd)
    {
        return Message.System($"Unknown command: {cmd}. Type /help for available commands.");
    }
}
