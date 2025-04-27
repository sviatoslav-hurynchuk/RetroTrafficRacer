using RetroTrafficRacer.ViewModels;
using RetroTrafficRacer.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;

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
        // Ініціалізуємо MainMenuViewModel
        var menuViewModel = new MainMenuViewModel();
        menuViewModel.ShowGameRequested += ShowGame;

        // Початково показуємо меню
        CurrentView = new MainMenuView { DataContext = menuViewModel };
    }

    // Метод для зміни на GameView
    private void ShowGame()
    {
        CurrentView = new GameView();
    }
}
