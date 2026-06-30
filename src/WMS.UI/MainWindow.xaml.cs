using System.Windows;
using WMS.UI.ViewModels;

namespace WMS.UI;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
