using Microsoft.AspNetCore.SignalR.Client;

const string url = "http://localhost:5000/chat";

await using var connection = new HubConnectionBuilder()
    .WithUrl(url)
    .Build();

connection.On<string, string>("Receive", (user, msg) =>
    Console.WriteLine($"[{user}]: {msg}"));

connection.On<string>("ReceiveSystem", msg =>
    Console.WriteLine($"[система] {msg}"));

await connection.StartAsync();
Console.WriteLine("Подключено. Ввод: <имя>:<сообщение>. Выход — 'exit'.");

while (true)
{
    var line = Console.ReadLine();
    if (line?.Trim().ToLower() == "exit") break;

    if (string.IsNullOrWhiteSpace(line)) continue;

    string name;
    string text;
    if (line.StartsWith('/'))
    {
        var room = line.TrimStart('/');
        await connection.InvokeAsync("JoinRoom", room);
        Console.WriteLine($"Вы вошли в комнату {room}");
        continue;
    }

    var parts = line.Split(':', 2);
    name = parts[0];
    text = parts.Length > 1 ? parts[1] : "";
    await connection.InvokeAsync("Send", name, text);
}