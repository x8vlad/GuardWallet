using System;
using Avalonia;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Notifications;
using Avalonia.Interactivity;
using GuardWallet.Services;
using Avalonia.Styling;

namespace GuardWallet.Views;

public partial class AuthorizationWindow : Window
{
    private WindowNotificationManager _notificationManager;
    public string userLogin { get; set; } =  string.Empty;
    public string userPassword { get; set; } =  string.Empty;

    public bool isDarkTheme {get; set;} = false;
    public AuthorizationWindow()
    {
        InitializeComponent();
        
        this.DataContext = this;
        
        _notificationManager = new WindowNotificationManager(this) 
        { 
            Position = NotificationPosition.BottomRight, 
            MaxItems = 3 
        };
    }
    
    private void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (!ValidationServices.isLoginFormValid(userLogin, userPassword))
        {
            Console.Write("Some fields are missing or epmty\n");    
            
            NotificationService.NotificationFunction("Warning!", "Warning", "Some fields are missing or empty", _notificationManager);        }
        else
        {
            DashboardWindow dashboardWindow = new DashboardWindow();
            dashboardWindow.Show();
            this.Close();
        }
    }


    private void ToggleButton_OnIsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (Application.Current != null) 
        {
            var app = Application.Current;
            
            if (isDarkTheme)
            {
                app.RequestedThemeVariant = ThemeVariant.Dark;
            }
            else
            {
                app.RequestedThemeVariant = ThemeVariant.Light;
            }
        }
    }
}