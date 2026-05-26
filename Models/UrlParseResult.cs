namespace NetworkConnectionAnalyzer.Models;

public class DnsAddressInfo
{
    public string Address { get; set; } = string.Empty;
    public string AddressType { get; set; } = string.Empty;
}

public class UrlParseResult
{
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public string OriginalInput { get; set; } = string.Empty;
    public string NormalizedUrl { get; set; } = string.Empty;

    public string Scheme { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public string PortDisplay { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public Dictionary<string, string> QueryParameters { get; set; } = new();
    public string Fragment { get; set; } = string.Empty;

    public string? HostAddressType { get; set; }

    public bool PingSuccess { get; set; }
    public string PingMessage { get; set; } = string.Empty;
    public long PingRoundtripMs { get; set; }

    public string HostName { get; set; } = string.Empty;
    public string? DnsError { get; set; }
    public List<string> Aliases { get; set; } = new();
    public List<DnsAddressInfo> ResolvedAddresses { get; set; } = new();
}
