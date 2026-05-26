using System.Collections.ObjectModel;
using System.Windows.Input;
using NetworkConnectionAnalyzer.Models;
using NetworkConnectionAnalyzer.Services;

namespace NetworkConnectionAnalyzer.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly NetworkInterfaceService _networkInterfaceService = new();
    private readonly UrlAnalyzerService _urlAnalyzerService = new();
    private readonly UrlHistoryService _urlHistoryService = new();

    private NetworkInterfaceInfo? _selectedInterface;
    private string _urlInput = string.Empty;
    private string _analysisOutput = string.Empty;
    private string _statusMessage = "Готово";
    private bool _isBusy;
    private UrlHistoryEntry? _selectedHistoryEntry;
    private List<UrlHistoryEntry> _historyStorage = new();

    public MainViewModel()
    {
        RefreshInterfacesCommand = new RelayCommand(_ => RefreshInterfaces());
        AnalyzeUrlCommand = new AsyncRelayCommand(
            async _ => await AnalyzeUrlAsync(),
            _ => !IsBusy && !string.IsNullOrWhiteSpace(UrlInput));
        LoadFromHistoryCommand = new RelayCommand(
            _ => LoadFromHistory(),
            _ => SelectedHistoryEntry != null);

        _historyStorage = _urlHistoryService.Load();
        foreach (var entry in _historyStorage)
            History.Add(entry);

        RefreshInterfaces();
    }

    public ObservableCollection<NetworkInterfaceInfo> Interfaces { get; } = new();
    public ObservableCollection<UrlHistoryEntry> History { get; } = new();

    public NetworkInterfaceInfo? SelectedInterface
    {
        get => _selectedInterface;
        set => SetProperty(ref _selectedInterface, value);
    }

    public string UrlInput
    {
        get => _urlInput;
        set
        {
            if (SetProperty(ref _urlInput, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public string AnalysisOutput
    {
        get => _analysisOutput;
        set => SetProperty(ref _analysisOutput, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public UrlHistoryEntry? SelectedHistoryEntry
    {
        get => _selectedHistoryEntry;
        set
        {
            if (SetProperty(ref _selectedHistoryEntry, value))
                CommandManager.InvalidateRequerySuggested();
        }
    }

    public ICommand RefreshInterfacesCommand { get; }
    public ICommand AnalyzeUrlCommand { get; }
    public ICommand LoadFromHistoryCommand { get; }

    private void RefreshInterfaces()
    {
        var selectedId = SelectedInterface?.Id;
        Interfaces.Clear();

        foreach (var item in _networkInterfaceService.GetAllInterfaces())
            Interfaces.Add(item);

        SelectedInterface = selectedId != null
            ? Interfaces.FirstOrDefault(i => i.Id == selectedId) ?? Interfaces.FirstOrDefault()
            : Interfaces.FirstOrDefault();

        StatusMessage = $"Загружено интерфейсов: {Interfaces.Count}";
    }

    private async Task AnalyzeUrlAsync()
    {
        IsBusy = true;
        StatusMessage = "Анализ URL...";

        try
        {
            var result = await _urlAnalyzerService.AnalyzeAsync(UrlInput);
            AnalysisOutput = UrlAnalyzerService.FormatResult(result);

            if (result.IsSuccess)
            {
                _historyStorage = _urlHistoryService.AddEntry(_historyStorage, result.NormalizedUrl);
                _urlHistoryService.Save(_historyStorage);

                History.Clear();
                foreach (var entry in _historyStorage)
                    History.Add(entry);

                StatusMessage = "Анализ завершён";
            }
            else
            {
                StatusMessage = "Ошибка анализа URL";
            }
        }
        catch (Exception ex)
        {
            AnalysisOutput = $"Неожиданная ошибка: {ex.Message}";
            StatusMessage = "Ошибка";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LoadFromHistory()
    {
        if (SelectedHistoryEntry == null)
            return;

        UrlInput = SelectedHistoryEntry.Url;
        StatusMessage = "URL загружен из истории";
    }
}
