using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RetroTrafficRacer.Models
{
    public class GameSettings : INotifyPropertyChanged
    {
        private static GameSettings? _instance;
        public static GameSettings Instance => _instance ??= new GameSettings();

        private Difficulty _currentDifficulty = Difficulty.Medium;
        public Difficulty CurrentDifficulty
        {
            get => _currentDifficulty;
            set
            {
                if (_currentDifficulty != value)
                {
                    _currentDifficulty = value;
                    OnPropertyChanged();
                }
            }
        }

        private GameSettings() { }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
