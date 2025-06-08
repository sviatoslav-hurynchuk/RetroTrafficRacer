using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class GameSettingsViewModel : BaseViewModel
    {
        private Difficulty _selectedDifficulty;

        public Difficulty SelectedDifficulty
        {
            get => _selectedDifficulty;
            set => SetProperty(ref _selectedDifficulty, value);
        }

        public ICommand SaveSettingsCommand { get; }

        public event Action SettingsSaved;

        public GameSettingsViewModel()
        {
            SelectedDifficulty = GameSettings.Instance.CurrentDifficulty;
            SaveSettingsCommand = new RelayCommand(SaveSettings);
        }

        private void SaveSettings()
        {
            GameSettings.Instance.CurrentDifficulty = SelectedDifficulty;
            SettingsSaved?.Invoke();
        }
    }
}
