using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace WpfTheming;

public partial class MainWindow : Window
{
    #region Routed Commands
    #region Close Command
    private static readonly RoutedCommand closeCommand = new();
    public static RoutedCommand CloseCommand = closeCommand;
    private void CanExecuteCloseCommand(object sender, CanExecuteRoutedEventArgs e)
        => e.CanExecute = e.Source is Control;
    private void ExecutedCloseCommand(object sender, ExecutedRoutedEventArgs e)
        => Close();
    #endregion
    #endregion

    public MainWindow()
    {
        InitializeComponent();
    }

    #region Events
    private void OnDrag(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }
    #endregion

    private void OnMenuToggle(object sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton tb && tb.Content is TextBlock txt)
        {
            if (tb.IsChecked == true)
                txt.Text = "Checked";
            else
                txt.Text = "Unchecked";
        }
    }

    private void OnThemeToggle(object sender, RoutedEventArgs e)
    {

    }
}