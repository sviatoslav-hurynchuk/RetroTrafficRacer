using RetroTrafficRacer.ViewModels;
using RetroTrafficRacer.Views;
using System.ComponentModel;

public class MainViewModel : BaseViewModel
{
    private object _currentView;

    public object CurrentView
    {
        get => _currentView;
        set => SetProperty(ref _currentView, value);
    }

    public MainViewModel()
    {
        ShowMenu();
    }

    private void ShowGame()
    {
        var gameViewModel = new GameViewModel();
        gameViewModel.ShowMenuRequested += ShowMenu;
        CurrentView = new GameView { DataContext = gameViewModel };
    }

    private void ShowMenu()
    {
        var menuViewModel = new MainMenuViewModel();
        menuViewModel.ShowGameRequested += ShowGame;
        CurrentView = new MainMenuView { DataContext = menuViewModel };
    }
}
