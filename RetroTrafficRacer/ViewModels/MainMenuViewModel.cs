using System;
using System.Windows.Input;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Models;
using RetroTrafficRacer.Data;

namespace RetroTrafficRacer.ViewModels
{
    public class MainMenuViewModel : BaseViewModel
    {
        public enum GameMode
        {
            SinglePlayer,
            TwoPlayers
        }
        private GameMode _selectedGameMode = GameMode.SinglePlayer;
        public GameMode SelectedGameMode
        {
            get => _selectedGameMode;
            set
            {
                _selectedGameMode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSinglePlayerSelected));
                OnPropertyChanged(nameof(IsTwoPlayersSelected));
            }
        }
        public bool IsSinglePlayerSelected => SelectedGameMode == GameMode.SinglePlayer;
        public bool IsTwoPlayersSelected => SelectedGameMode == GameMode.TwoPlayers;
        
        public string LoggedInPlayerName => GameSession.Instance.CurrentPlayer?.PlayerName ?? "Unknown";
        public Difficulty CurrentDifficulty => GameSettings.Instance.CurrentDifficulty;
        public enum PlayerMode { Single, TwoPlayers }
        public PlayerMode SelectedMode { get; set; }
        public event Action<GameMode> GameModeChanged;

        public ICommand SetSinglePlayerCommand => new RelayCommand(() =>
        {
            SelectedGameMode = GameMode.SinglePlayer;
            GameModeChanged?.Invoke(SelectedGameMode);
        });

        public ICommand SetTwoPlayersCommand => new RelayCommand(() =>
        {
            SelectedGameMode = GameMode.TwoPlayers;
            GameModeChanged?.Invoke(SelectedGameMode);
        });

        public event Action ShowGameRequested;
        public event Action ShowSettingsRequested;
        public event Action ShowGarageRequested;
        public event Action LogOutRequested;
        public event Action ShowLeaderboardRequested;

        public ICommand ShowGameCommand { get; }
        public ICommand ShowSettingsCommand { get; }
        public ICommand ShowGarageCommand { get; }
        public ICommand ShowLeaderboardCommand { get; }

        public ICommand QuitCommand { get; }
        public ICommand AddMoneyCommand { get; }
        public ICommand LogOutCommand { get; }

        public MainMenuViewModel()
        {
            ShowGameCommand = new RelayCommand(OnShowGameRequested);
            ShowSettingsCommand = new RelayCommand(OnShowSettingsRequested);
            ShowGarageCommand = new RelayCommand(OnShowGarageRequested);
            ShowLeaderboardCommand = new RelayCommand(OnShowLeaderboardRequested);
            QuitCommand = new RelayCommand(QuitGame);
            AddMoneyCommand = new RelayCommand(AddMoney);
            LogOutCommand = new RelayCommand(LogOut);

        }

        public int Balance
        {
            get => GameSession.Instance.CurrentPlayer?.Money ?? 0;
            set
            {
                if (GameSession.Instance.CurrentPlayer != null)
                {
                    GameSession.Instance.CurrentPlayer.Money = value;
                    OnPropertyChanged(nameof(Balance));
                }
            }
        }

        private void AddMoney()
        {
            Balance += 10000;

            try
            {
                using (var context = new GameDbContext())
                {
                    context.PlayerProfiles.Update(GameSession.Instance.CurrentPlayer);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні балансу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnShowGameRequested() => ShowGameRequested?.Invoke();
        private void OnShowSettingsRequested() => ShowSettingsRequested?.Invoke();
        private void OnShowGarageRequested() => ShowGarageRequested?.Invoke();
        private void OnShowLeaderboardRequested() => ShowLeaderboardRequested?.Invoke();
        private void QuitGame() => Application.Current.Shutdown();
        private void LogOut()
        {
            GameSession.Instance.CurrentPlayer = null;
            GameSession.Instance.CurrentPlayer2 = null;
            LogOutRequested?.Invoke();
        }

    }
}
