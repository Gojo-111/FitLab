using System.ComponentModel;
using System.Windows;
using FitLab.App.ViewModels;

namespace FitLab.App.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = _viewModel = viewModel;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        e.Cancel = !_viewModel.ConfirmLeaveSession();
        base.OnClosing(e);
    }
}
