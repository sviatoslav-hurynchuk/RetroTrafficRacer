using RetroTrafficRacer.ViewModels;
using RetroTrafficRacer.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class MainViewModel : INotifyPropertyChanged
{
    private object _currentView;

    public object CurrentView
    {
        get => _currentView;
        set
        {
            if (_currentView != value)
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }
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

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
