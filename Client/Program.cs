using System.Net.WebSockets;
using System.Text;

var serverUri = "ws://localhost:5000/ws";
if (args.Length > 0)
{
    serverUri = args[0];
}

using var client = new ClientWebSocket();
Console.WriteLine($"Connecting to {serverUri}...");

try
{
    await client.ConnectAsync(new Uri(serverUri), CancellationToken.None);
    Console.WriteLine("Connected!");

    var cts = new CancellationTokenSource();

    // Start a task to receive messages
    var receiveTask = ReceiveMessages(client, cts.Token);

    Console.WriteLine("Type messages to send (or 'exit' to quit):");
    while (client.State == WebSocketState.Open)
    {
        var message = Console.ReadLine();
        if (string.IsNullOrEmpty(message) || message.ToLower() == "exit")
        {
            break;
        }

        var buffer = Encoding.UTF8.GetBytes(message);
        await client.SendAsync(new ArraySegment<byte>(buffer), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    if (client.State == WebSocketState.Open)
    {
        await client.CloseAsync(WebSocketCloseStatus.NormalClosure, "User exited", CancellationToken.None);
    }
    
    cts.Cancel();
    await receiveTask;
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

static async Task ReceiveMessages(ClientWebSocket client, CancellationToken token)
{
    var buffer = new byte[1024 * 4];
    try
    {
        while (client.State == WebSocketState.Open && !token.IsCancellationRequested)
        {
            var result = await client.ReceiveAsync(new ArraySegment<byte>(buffer), token);
            if (result.MessageType == WebSocketMessageType.Close)
            {
                Console.WriteLine("Server closed the connection.");
                break;
            }

            var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
            Console.WriteLine($"\nReceived from server: {message}");
            Console.Write("Send message: ");
        }
    }
    catch (OperationCanceledException) { /* Task canceled */ }
    catch (Exception ex)
    {
        Console.WriteLine($"\nReceive error: {ex.Message}");
    }
}
