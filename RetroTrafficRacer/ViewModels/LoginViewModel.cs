using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;
using System.Windows.Input;
using System.Windows;


namespace RetroTrafficRacer.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly GameDbContext _db = new();

        public event Action<PlayerProfile> LoginSuccessful;


        private string _playerName;
        public string PlayerName
        {
            get => _playerName;
            set => SetProperty(ref _playerName, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand QuitCommand => new RelayCommand(Quit);

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(Login);
        }

        private void Login()
        {
            if (string.IsNullOrWhiteSpace(PlayerName)) return;

            var existingPlayer = _db.PlayerProfiles.FirstOrDefault(p => p.PlayerName == PlayerName);
            PlayerProfile newProfile = null;

            if (existingPlayer == null)
            {
                newProfile = new PlayerProfile
                {
                    PlayerName = PlayerName,
                    Money = 0
                };
                _db.PlayerProfiles.Add(newProfile);
                _db.SaveChanges();
            }

            GameSession.CurrentPlayer = existingPlayer ?? newProfile;
            LoginSuccessful?.Invoke(existingPlayer);


            // TODO: Перехід до головного меню або наступного вікна
        }
        private void Quit()
        {
            Application.Current.Shutdown(); // Закриває програму
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
