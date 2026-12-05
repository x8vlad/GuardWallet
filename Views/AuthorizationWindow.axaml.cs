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
using System.ComponentModel;    
namespace GuardWallet.Views;

public partial class AuthorizationWindow : Window, INotifyPropertyChanged
{
    private string _userPassword = string.Empty;

    
    
    private WindowNotificationManager _notificationManager;
    public string userLogin { get; set; } =  string.Empty;

    public string userPassword
    {
        get { return _userPassword; }
        set
        {
            _userPassword =  value; 
            OnPropertyChanged(nameof(userPassword));
            OnPropertyChanged(nameof(PasswordStrength));
            OnPropertyChanged(nameof(passwdStrength));
        }
    }

    public bool isDarkTheme {get; set;} = true;

    public int PasswordStrength
    {
        get => EvaluatePasswordStrength(userPassword);
    }

    public string passwdStrength {get; set;} = string.Empty;
    
    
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

    private int EvaluatePasswordStrength(string password)
    {
        // codee to evaluate 
        
        return 0;
    }
    
    public new event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}