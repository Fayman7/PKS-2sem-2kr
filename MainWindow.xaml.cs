using System.Windows;
using System.Windows.Input;
using NetworkConnectionAnalyzer.ViewModels;

namespace NetworkConnectionAnalyzer;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    private void HistoryListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel viewModel && viewModel.LoadFromHistoryCommand.CanExecute(null))
            viewModel.LoadFromHistoryCommand.Execute(null);
    }
}
