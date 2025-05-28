using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly GameDbContext _db = new();

        private string _playerName;
        public string PlayerName
        {
            get => _playerName;
            set => SetProperty(ref _playerName, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand QuitCommand { get; }

        public event Action<PlayerProfile>? LoginSuccessful;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(Login);
            QuitCommand = new RelayCommand(Quit);
        }

        private void Login()
        {
            if (string.IsNullOrWhiteSpace(PlayerName))
            {
                MessageBox.Show("Будь ласка, введіть ім'я гравця.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Шукаємо гравця з усіма потрібними навігаційними властивостями
            var player = _db.PlayerProfiles
                .Include(p => p.OwnedCars)
                .Include(p => p.SelectedCar)
                .FirstOrDefault(p => p.PlayerName == PlayerName);

            if (player == null)
            {
                // Якщо гравець не знайдений - створюємо нового
                var firstCar = _db.Cars.FirstOrDefault();

                if (firstCar == null)
                {
                    MessageBox.Show("Помилка: В базі даних немає жодної машини.", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                player = new PlayerProfile
                {
                    PlayerName = PlayerName,
                    Money = 0,
                    SelectedCarId = firstCar.Id,
                    OwnedCars = new List<OwnedCar>
    {
        new OwnedCar { CarId = 1 }
    }
                };

                // Додаємо профіль до БД
                _db.PlayerProfiles.Add(player);
                _db.SaveChanges();

                // Завантажуємо створеного профіля з усіма зв'язками (щоб уникнути проблем з навігаційними властивостями)
                player = _db.PlayerProfiles
                    .Include(p => p.OwnedCars)
                    .Include(p => p.SelectedCar)
                    .FirstOrDefault(p => p.PlayerName == PlayerName)!;
            }

            // Зберігаємо поточного гравця у сесії гри
            GameSession.Instance.CurrentPlayer = player;

            LoginSuccessful?.Invoke(player);
        }

        private void Quit()
        {
            Application.Current.Shutdown();
        }
    }
}
