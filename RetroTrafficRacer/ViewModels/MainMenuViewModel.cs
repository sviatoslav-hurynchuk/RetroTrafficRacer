using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Models;
using System.Windows;


namespace RetroTrafficRacer.ViewModels
{
    public class MainMenuViewModel : BaseViewModel
    {
        public string LoggedInPlayerName => GameSession.CurrentPlayer?.PlayerName ?? "Unknown";

        public event Action ShowGameRequested;
        public event Action ShowSettingsRequested;
        public event Action ShowGarageRequested;
        public Difficulty CurrentDifficulty => GameSettings.Instance.CurrentDifficulty;

        public ICommand ShowGameCommand { get; }
        public ICommand ShowSettingsCommand { get; }
        public ICommand ShowGarageCommand { get; }

        public ICommand QuitCommand { get; }

        public MainMenuViewModel()
        {
            ShowGameCommand = new RelayCommand(OnShowGameRequested);
            ShowSettingsCommand = new RelayCommand(OnShowSettingsRequested);
            ShowGarageCommand = new RelayCommand(OnShowGarageRequested);

            QuitCommand = new RelayCommand(QuitGame);

        }

        private void OnShowGameRequested()
        {
            ShowGameRequested?.Invoke();
        }
        private void OnShowSettingsRequested()
        {
            ShowSettingsRequested?.Invoke();
        }
        private void OnShowGarageRequested()
        {
            ShowGarageRequested?.Invoke();
        }
        private void QuitGame()
        {
            Application.Current.Shutdown();
        }
    }
}
