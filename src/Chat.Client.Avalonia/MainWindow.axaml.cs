using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Microsoft.AspNetCore.SignalR.Client;

namespace Chat.Client.Avalonia;

public partial class MainWindow : Window
{
    private readonly HubConnection _conn;

    public MainWindow()
    {
        InitializeComponent();

        _conn = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/chat")
            .WithAutomaticReconnect()
            .Build();

        _conn.On<string, string>("Receive", (user, msg) =>
            Dispatcher.UIThread.Post(() =>
                MessagesList.Items.Add($"{user}: {msg}")));

        _conn.On<string>("ReceiveSystem", msg =>
            Dispatcher.UIThread.Post(() =>
                MessagesList.Items.Add($"[система] {msg}")));
    }

    protected override async void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        await _conn.StartAsync();
        Title = "SignalR Chat — подключено";
    }

    private async void SendBtn_Click(object? sender, RoutedEventArgs e)
        => await SendMessage();

    private async void MessageBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            await SendMessage();
    }

    private async Task SendMessage()
    {
        var text = MessageBox.Text;
        if (string.IsNullOrWhiteSpace(text)) return;

        await _conn.InvokeAsync("Send", Environment.UserName, text);
        MessageBox.Text = "";
    }
}