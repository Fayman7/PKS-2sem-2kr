using System.IO;
using System.Text.Json;
using NetworkConnectionAnalyzer.Models;

namespace NetworkConnectionAnalyzer.Services;

public class UrlHistoryService
{
    private const int MaxEntries = 50;
    private readonly string _historyFilePath;

    public UrlHistoryService()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NetworkConnectionAnalyzer");
        Directory.CreateDirectory(folder);
        _historyFilePath = Path.Combine(folder, "history.json");
    }

    public List<UrlHistoryEntry> Load()
    {
        if (!File.Exists(_historyFilePath))
            return new List<UrlHistoryEntry>();

        try
        {
            var json = File.ReadAllText(_historyFilePath);
            return JsonSerializer.Deserialize<List<UrlHistoryEntry>>(json) ?? new List<UrlHistoryEntry>();
        }
        catch
        {
            return new List<UrlHistoryEntry>();
        }
    }

    public void Save(IEnumerable<UrlHistoryEntry> entries)
    {
        var json = JsonSerializer.Serialize(entries.ToList(), new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_historyFilePath, json);
    }

    public List<UrlHistoryEntry> AddEntry(List<UrlHistoryEntry> current, string url)
    {
        var updated = current
            .Where(e => !string.Equals(e.Url, url, StringComparison.OrdinalIgnoreCase))
            .ToList();

        updated.Insert(0, new UrlHistoryEntry
        {
            Url = url,
            CheckedAt = DateTime.Now
        });

        if (updated.Count > MaxEntries)
            updated = updated.Take(MaxEntries).ToList();

        return updated;
    }
}
