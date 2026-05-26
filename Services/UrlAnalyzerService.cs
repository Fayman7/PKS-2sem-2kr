using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using NetworkConnectionAnalyzer.Helpers;
using NetworkConnectionAnalyzer.Models;

namespace NetworkConnectionAnalyzer.Services;

public class UrlAnalyzerService
{
    public async Task<UrlParseResult> AnalyzeAsync(string input, CancellationToken cancellationToken = default)
    {
        var result = new UrlParseResult
        {
            OriginalInput = input
        };

        if (string.IsNullOrWhiteSpace(input))
        {
            result.IsSuccess = false;
            result.ErrorMessage = "Введите URL или URI.";
            return result;
        }

        if (!TryParseUri(input.Trim(), out var uri, out var error))
        {
            result.IsSuccess = false;
            result.ErrorMessage = error;
            return result;
        }

        result.IsSuccess = true;
        result.NormalizedUrl = uri.ToString();
        result.Scheme = uri.Scheme;
        result.Host = uri.Host;
        result.PortDisplay = uri.IsDefaultPort
            ? $"{uri.Port} (по умолчанию для {uri.Scheme})"
            : uri.Port.ToString();
        result.Path = string.IsNullOrEmpty(uri.AbsolutePath) ? "/" : uri.AbsolutePath;
        result.QueryParameters = FormattingHelper.ParseQueryString(uri.Query);
        result.Fragment = string.IsNullOrEmpty(uri.Fragment) ? "—" : uri.Fragment.TrimStart('#');
        result.HostAddressType = AddressClassifier.ClassifyHost(uri.Host);

        await RunPingAsync(uri.Host, result, cancellationToken);
        await RunDnsLookupAsync(uri.Host, result, cancellationToken);

        return result;
    }

    private static bool TryParseUri(string input, out Uri uri, out string error)
    {
        if (Uri.TryCreate(input, UriKind.Absolute, out uri!) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps ||
             uri.Scheme == Uri.UriSchemeFtp || uri.Scheme == "file"))
        {
            error = string.Empty;
            return true;
        }

        if (Uri.TryCreate("https://" + input, UriKind.Absolute, out uri!))
        {
            error = string.Empty;
            return true;
        }

        if (Uri.TryCreate("http://" + input, UriKind.Absolute, out uri!))
        {
            error = string.Empty;
            return true;
        }

        uri = null!;
        error = "Не удалось распознать URL. Укажите схему (http/https) или корректный адрес.";
        return false;
    }

    private static async Task RunPingAsync(string host, UrlParseResult result, CancellationToken cancellationToken)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(host, 3000);
            result.PingSuccess = reply.Status == IPStatus.Success;
            result.PingRoundtripMs = reply.RoundtripTime;

            result.PingMessage = reply.Status switch
            {
                IPStatus.Success => $"доступен, RTT = {reply.RoundtripTime} мс",
                IPStatus.TimedOut => "таймаут (хост не ответил за 3 с)",
                _ => $"статус: {reply.Status}"
            };
        }
        catch (Exception ex)
        {
            result.PingSuccess = false;
            result.PingMessage = $"ошибка: {ex.Message}";
        }
    }

    private static async Task RunDnsLookupAsync(string host, UrlParseResult result, CancellationToken cancellationToken)
    {
        try
        {
            var entry = await Dns.GetHostEntryAsync(host, cancellationToken);
            result.HostName = entry.HostName;
            result.Aliases = entry.Aliases.ToList();
            result.ResolvedAddresses = entry.AddressList
                .Select(a => new DnsAddressInfo
                {
                    Address = a.ToString(),
                    AddressType = AddressClassifier.Classify(a)
                })
                .ToList();
        }
        catch (Exception ex)
        {
            result.HostName = "—";
            result.DnsError = ex.Message;
        }
    }

    public static string FormatResult(UrlParseResult result)
    {
        if (!result.IsSuccess)
            return result.ErrorMessage ?? "Ошибка анализа.";

        var builder = new StringBuilder();
        builder.AppendLine("=== Компоненты URL ===");
        builder.AppendLine($"Исходный ввод: {result.OriginalInput}");
        builder.AppendLine($"Нормализованный URL: {result.NormalizedUrl}");
        builder.AppendLine($"Схема (протокол): {result.Scheme}");
        builder.AppendLine($"Хост: {result.Host}");
        builder.AppendLine($"Порт: {result.PortDisplay}");
        builder.AppendLine($"Путь: {result.Path}");
        builder.AppendLine("Параметры запроса:");
        builder.AppendLine(FormattingHelper.FormatQueryParameters(result.QueryParameters));
        builder.AppendLine($"Фрагмент: {result.Fragment}");

        if (result.HostAddressType != null)
            builder.AppendLine($"Тип адреса хоста: {result.HostAddressType}");

        builder.AppendLine();
        builder.AppendLine("=== Ping ===");
        builder.AppendLine(result.PingMessage);

        builder.AppendLine();
        builder.AppendLine("=== DNS ===");
        builder.AppendLine($"Имя хоста: {result.HostName}");
        if (result.Aliases.Count > 0)
            builder.AppendLine($"Псевдонимы: {string.Join(", ", result.Aliases)}");

        if (!string.IsNullOrEmpty(result.DnsError))
        {
            builder.AppendLine($"Ошибка DNS: {result.DnsError}");
        }
        else if (result.ResolvedAddresses.Count == 0)
        {
            builder.AppendLine("Адреса: не получены");
        }
        else
        {
            builder.AppendLine("Адреса:");
            foreach (var address in result.ResolvedAddresses)
                builder.AppendLine($"  {address.Address} — {address.AddressType}");
        }

        return builder.ToString().TrimEnd();
    }
}
