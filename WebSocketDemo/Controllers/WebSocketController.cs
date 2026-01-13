using System.Net.WebSockets;
using WebSocketDemo.Models;
using WebSocketDemo.Services;

namespace WebSocketDemo.Controllers;

public class WebSocketController : IWebSocketController
{
    private readonly IClientManager _clientManager;
    private readonly IMessageService _messageService;
    private readonly ICommandController _commandController;
    private readonly ILogger<WebSocketController> _logger;

    public WebSocketController(
        IClientManager clientManager,
        IMessageService messageService,
        ICommandController commandController,
        ILogger<WebSocketController> logger)
    {
        _clientManager = clientManager;
        _messageService = messageService;
        _commandController = commandController;
        _logger = logger;
    }

    public async Task HandleConnectionAsync(WebSocket socket)
    {
        var client = _clientManager.AddClient(socket);
        _logger.LogInformation("[+] Client connected: {ClientId} (Total: {Count})",
            client.Id, _clientManager.ClientCount);

        try
        {
            await OnConnectedAsync(client);
            await ProcessMessagesAsync(client);
        }
        finally
        {
            _clientManager.RemoveClient(client.Id);
            _logger.LogInformation("[-] Client disconnected: {ClientId} (Total: {Count})",
                client.Id, _clientManager.ClientCount);
            await OnDisconnectedAsync(client);
        }
    }

    private async Task OnConnectedAsync(Client client)
    {
        // Send welcome message
        var welcome = Message.System(
            $"Welcome! Your ID: {client.Id}. Connected clients: {_clientManager.ClientCount}"
        );
        await _messageService.SendAsync(client.Socket, welcome);

        // Broadcast join notification
        var joinMessage = new Message
        {
            From = "system",
            Text = $"User {client.Id} joined the chat",
            Type = MessageType.Join
        };
        await _messageService.BroadcastAsync(joinMessage, client.Id);
    }

    private async Task OnDisconnectedAsync(Client client)
    {
        var leaveMessage = new Message
        {
            From = "system",
            Text = $"User {client.Id} left the chat",
            Type = MessageType.Leave
        };
        await _messageService.BroadcastAsync(leaveMessage);
    }

    private async Task ProcessMessagesAsync(Client client)
    {
        while (client.IsConnected)
        {
            var text = await _messageService.ReceiveAsync(client.Socket);

            if (text == null)
                break;

            _logger.LogInformation("[{ClientId}] {Message}", client.Id, text);

            if (text.StartsWith('/'))
            {
                var response = await _commandController.ExecuteAsync(client.Id, text);
                await _messageService.SendAsync(client.Socket, response);
            }
            else
            {
                var chatMessage = Message.Chat(client.Id, text);
                await _messageService.BroadcastAsync(chatMessage);
            }
        }
    }
}
