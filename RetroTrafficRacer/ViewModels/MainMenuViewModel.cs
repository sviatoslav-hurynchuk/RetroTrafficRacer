using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Views;

namespace RetroTrafficRacer.ViewModels
{
    public class MainMenuViewModel : BaseViewModel
    {
        public event Action ShowGameRequested;

        public ICommand ShowGameCommand { get; }

        // Конструктор
        public MainMenuViewModel()
        {
            // Команда для запуску гри
            ShowGameCommand = new RelayCommand(OnShowGameRequested);
        }

        // Метод для запуску гри
        private void OnShowGameRequested()
        {
            // Викликаємо подію, яку обробляє MainViewModel
            ShowGameRequested?.Invoke();
        }

       


}
}
