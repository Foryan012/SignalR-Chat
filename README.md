# SignalR Chat

Приложение-чат реального времени на ASP.NET Core SignalR с тремя типами клиентов: консольным (.NET), графическим (AvaloniaUI) и веб-клиентом (TypeScript/Vite). Сборка всего решения автоматизирована через Cake (dotnet tool), версии пакетов управляются централизованно через CPM.

## Состав

| Компонент | Технология | Папка |
|---|---|---|
| Сервер | ASP.NET Core, SignalR Hub | `src/Chat.Server` |
| Консольный клиент | .NET Console, SignalR.Client | `src/Chat.Client.Console` |
| Графический клиент | AvaloniaUI, SignalR.Client | `src/Chat.Client.Avalonia` |
| Веб-клиент | TypeScript, Vite, @microsoft/signalr | `src/Chat.Client.Web` |

## Возможности Hub

- Рассылка сообщений всем клиентам (`Send` -> `Receive`).
- Уведомления о подключении/отключении участников (`ReceiveSystem`).
- Комнаты: подписка на группу (`JoinRoom`) и отправка в группу (`SendToRoom`).

## Сборка

Требуется .NET 10 SDK (сервер), .NET 9 (клиенты) и Node.js.

```bash
dotnet tool restore
dotnet cake build.cake
```

## Запуск

```bash
# Сервер (по умолчанию http://localhost:5000)
dotnet run --project src/Chat.Server --configuration Release

# Консольный клиент (ввод: Имя:сообщение, комнаты: /комната, выход: exit)
dotnet run --project src/Chat.Client.Console --configuration Release

# Графический клиент
dotnet run --project src/Chat.Client.Avalonia --configuration Release

# Веб-клиент
cd src/Chat.Client.Web
npm run dev
```

Откройте несколько клиентов и убедитесь, что сообщение одного мгновенно появляется у всех, а подключение/отключение участников фиксируется системным сообщением.