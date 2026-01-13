namespace WebSocketDemo.Models;

public class Message
{
    public string From { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Timestamp { get; set; } = DateTime.UtcNow.ToString("HH:mm:ss");
    public MessageType Type { get; set; } = MessageType.Chat;

    public static Message System(string text) => new()
    {
        From = "system",
        Text = text,
        Type = MessageType.System
    };

    public static Message Chat(string from, string text) => new()
    {
        From = from,
        Text = text,
        Type = MessageType.Chat
    };

    public static Message Echo(string text) => new()
    {
        From = "echo",
        Text = text,
        Type = MessageType.Echo
    };
}

public enum MessageType
{
    System,
    Chat,
    Echo,
    Join,
    Leave
}
