using System.Windows;
using TtecCameraTool.Services;

namespace TtecCameraTool;

public partial class MainWindow : Window
{
    private readonly MainWindowState _state;

    public MainWindow(MainWindowState state)
    {
        _state = state;
        InitializeComponent();
        DataContext = _state;
    }

    private async void RefreshDevices_Click(object sender, RoutedEventArgs e)
    {
        await _state.RefreshDevicesAsync();
    }

    private void UseExpectedDevice_Click(object sender, RoutedEventArgs e)
    {
        _state.UseExpectedDevice();
    }

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        await _state.LoginAsync();
    }

    private async void Logout_Click(object sender, RoutedEventArgs e)
    {
        await _state.LogoutAsync();
    }

    private async void ReloadInfo_Click(object sender, RoutedEventArgs e)
    {
        await _state.ReloadInfoAsync();
    }

    private void PasswordBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.PasswordBox passwordBox)
        {
            _state.LoginPassword = passwordBox.Password;
        }
    }
}
