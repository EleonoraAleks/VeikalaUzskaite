using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using VeikalaUzskaite.Models;

namespace VeikalaUzskaite;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void OpenMain(User user)
    {
        var main = new MainWindow(user);
        
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = main;
        
        main.Show();
        Close();
    }

    private void Admin_Click(object? sender, RoutedEventArgs e)
    {
        OpenMain(new Admin("Administrators"));
    }

    private void Seller_Click(object? sender, RoutedEventArgs e)
    {
        OpenMain(new Seller("Pārdevējs"));
    }
}