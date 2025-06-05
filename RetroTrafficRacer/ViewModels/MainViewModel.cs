using System.Windows;
using RetroTrafficRacer.Models;
using RetroTrafficRacer.ViewModels;
using RetroTrafficRacer.Views;
using static RetroTrafficRacer.ViewModels.MainMenuViewModel;

public class MainViewModel : BaseViewModel
{
    
    private GameMode _selectedGameMode = GameMode.SinglePlayer;
    public void SetGameMode(GameMode mode)
    {
        _selectedGameMode = mode;
    }

    private PlayerProfile _playerProfile;

    private object _currentView;

    public object CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public MainViewModel()
    {
        ShowLogin();
    }

    private void ShowGame()
    {
        Application.Current.MainWindow.WindowStyle = WindowStyle.None;
        Application.Current.MainWindow.WindowState = WindowState.Maximized;

        var gameViewModel = new GameViewModel(_selectedGameMode);
        gameViewModel.ShowMenuRequested += ShowMenu;
        gameViewModel.RestartRequested += ShowGame;

        CurrentView = new GameView { DataContext = gameViewModel };
    }


    private void ShowMenu()
    {
        var menuViewModel = new MainMenuViewModel();
        menuViewModel.GameModeChanged += SetGameMode;
        menuViewModel.ShowGameRequested += ShowGame;
        menuViewModel.ShowSettingsRequested += ShowSettings;
        menuViewModel.ShowGarageRequested += ShowGarage;
        menuViewModel.LogOutRequested += ShowLogin;
        menuViewModel.ShowLeaderboardRequested += ShowLeaderboard;

        CurrentView = new MainMenuView { DataContext = menuViewModel };
    }
    private void ShowSettings()
    {
        var settingsViewModel = new GameSettingsViewModel();
        settingsViewModel.SettingsSaved += ShowMenu;
        CurrentView = new SettingsView { DataContext = settingsViewModel };
    }
    private void ShowLogin()
    {
        var loginViewModel = new LoginViewModel();
        loginViewModel.LoginSuccessful += profile =>
        {
            _playerProfile = profile;
            ShowMenu();
        };
        CurrentView = new LoginView { DataContext = loginViewModel };
    }
    private void ShowLeaderboard()
    {
        var leaderboardViewModel = new LeaderboardViewModel();
        leaderboardViewModel.RequestNavigateToMenu += ShowMenu;
        CurrentView = new LeaderboardView { DataContext = leaderboardViewModel };
    }
    private void ShowGarage()
    {
        var garageViewModel = new GarageViewModel(_playerProfile);
        garageViewModel.ReturnToMenuRequested += ShowMenu; 
        CurrentView = new GarageView(_playerProfile){ DataContext = garageViewModel };
    }


}
