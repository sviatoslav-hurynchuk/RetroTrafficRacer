using RetroTrafficRacer.ViewModels;
using RetroTrafficRacer.Views;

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
        gameViewModel.RestartRequested += ShowGame; // 🔁 Ось правильна підписка на рестарт

        CurrentView = new GameView { DataContext = gameViewModel };
    }

    private void ShowMenu()
    {
        var menuViewModel = new MainMenuViewModel();
        menuViewModel.ShowGameRequested += ShowGame;

        CurrentView = new MainMenuView { DataContext = menuViewModel };
    }
}
