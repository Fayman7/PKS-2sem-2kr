# Анализатор сетевых подключений

WPF-приложение (.NET 8) для просмотра сетевых интерфейсов компьютера и анализа URL/URI: парсинг адреса, ping, DNS, классификация IP и история проверок.

## Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (или новее)
- Windows (WPF)

## Быстрый запуск

1. Откройте терминал в папке проекта:

```powershell
cd c:\Users\User\source\repos\NetworkConnectionAnalyzer
```

2. Соберите и запустите приложение:

```powershell
dotnet run
```

Либо одной командой из любой папки:

```powershell
dotnet run --project c:\Users\User\source\repos\NetworkConnectionAnalyzer\NetworkConnectionAnalyzer.csproj
```

3. В Visual Studio: откройте `NetworkConnectionAnalyzer.csproj` и нажмите **F5**.

## Что умеет приложение

- **Интерфейсы** — список адаптеров (`System.Net.NetworkInformation`): IP, маска, MAC, статус, скорость, тип.
- **URL** — разбор схемы, хоста, порта, пути, query и фрагмента; ping хоста; DNS-запрос; тип адреса (loopback / частный / публичный / link-local).
- **История** — последние проверенные URL сохраняются в  
  `%LocalAppData%\NetworkConnectionAnalyzer\history.json`.

## Примеры для проверки

| Ввод | Ожидаемый результат |
|------|---------------------|
| `https://example.com` | Парсинг URL, DNS, ping (если сеть доступна) |
| `127.0.0.1` | Тип адреса: loopback |
| `google.com` | Автодобавление схемы `https://` |

> При первом ping Windows может запросить разрешение брандмауэра — это нормально.

## Сборка без запуска

```powershell
dotnet build -c Release
```

Исполняемый файл: `bin\Release\net8.0-windows\NetworkConnectionAnalyzer.exe`

## Структура проекта

```
NetworkConnectionAnalyzer/
├── Models/          # DTO интерфейсов и результатов анализа
├── Services/        # Сеть, URL, история
├── ViewModels/      # MVVM
├── Helpers/         # Форматирование MAC, скорости, query
├── MainWindow.xaml  # UI
└── App.xaml
```
