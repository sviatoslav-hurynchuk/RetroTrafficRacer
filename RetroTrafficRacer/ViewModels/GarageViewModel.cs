using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class GarageViewModel : BaseViewModel
    {
        private readonly GameDbContext _context;
        private int _currentCarIndex;

        public PlayerProfile Player { get; }
        public ObservableCollection<Car> AvailableCars { get; }

        private Car _currentCar;
        public Car CurrentCar
        {
            get => _currentCar;
            set
            {
                if (_currentCar != value)
                {
                    _currentCar = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CarInfo));
                    OnPropertyChanged(nameof(CarName));
                    OnPropertyChanged(nameof(IsCurrentCarOwned));
                    OnPropertyChanged(nameof(CanBuyCurrentCar));
                    OnPropertyChanged(nameof(IsCurrentCarSelected));
                    RaiseCommandStates();
                }
            }
        }

        public int PlayerMoney => Player.Money;
        public string CarInfo => CurrentCar?.CarInfo ?? string.Empty;
        public string CarName => CurrentCar?.Name ?? string.Empty;

        // Перевірка власності через проміжну таблицю OwnedCars
        public bool IsCurrentCarOwned => CurrentCar != null && Player.OwnedCars.Any(oc => oc.CarId == CurrentCar.Id);
        public bool CanBuyCurrentCar => CurrentCar != null && !IsCurrentCarOwned && PlayerMoney >= CurrentCar.Price;
        public bool IsCurrentCarSelected => CurrentCar?.Id == Player.SelectedCarId;

        public ICommand BuyCarCommand { get; }
        public ICommand SelectCarCommand { get; }
        public ICommand PreviousCarCommand { get; }
        public ICommand NextCarCommand { get; }
        public ICommand BackToMenuCommand { get; }

        public event Action? ReturnToMenuRequested;

        public GarageViewModel(PlayerProfile playerProfile)
        {
            _context = new GameDbContext();

            // Завантажуємо PlayerProfile разом з OwnedCars і машинами OwnedCars
            Player = _context.PlayerProfiles
                .Include(p => p.OwnedCars)
                    .ThenInclude(oc => oc.Car)
                .FirstOrDefault(p => p.PlayerProfileId == playerProfile.PlayerProfileId)
                ?? throw new InvalidOperationException("Player not found in database");

            var allCars = _context.Cars.ToList();

            AvailableCars = new ObservableCollection<Car>(
                allCars.Select(car => new Car
                {
                    Id = car.Id,
                    Name = car.Name,
                    Price = car.Price,
                    ImageSource = car.ImageSource,
                    IsSelected = car.Id == Player.SelectedCarId,
                    IsOwned = Player.OwnedCars.Any(oc => oc.CarId == car.Id),
                    CarInfo = $"Type: {car.CarType}, Info: {car.CarInfo}, Price: {car.Price}$"
                }));

            _currentCarIndex = Player.SelectedCarId != null
                ? AvailableCars.ToList().FindIndex(c => c.Id == Player.SelectedCarId)
                : 0;

            BuyCarCommand = new RelayCommand(BuyCar, () => CanBuyCurrentCar);
            SelectCarCommand = new RelayCommand(SelectCar, () => CanSelectCar);
            PreviousCarCommand = new RelayCommand(ShowPreviousCar, () => _currentCarIndex > 0);
            NextCarCommand = new RelayCommand(ShowNextCar, () => _currentCarIndex < AvailableCars.Count - 1);
            BackToMenuCommand = new RelayCommand(() => ReturnToMenuRequested?.Invoke());
            if (Player.SelectedCarId == null)
            {
                var firstOwnedCar = AvailableCars.FirstOrDefault(c => c.IsOwned);
                if (firstOwnedCar != null)
                    SetSelectedCar(firstOwnedCar);
            }
            RefreshCarView();
        }

        private void BuyCar()
        {
            if (!CanBuyCurrentCar)
                return;

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                Player.Money -= CurrentCar.Price;

                // Створюємо запис у проміжній таблиці OwnedCar
                var ownedCar = new OwnedCar
                {
                    PlayerProfileId = Player.PlayerProfileId,
                    CarId = CurrentCar.Id
                };
                _context.OwnedCars.Add(ownedCar);

                _context.SaveChanges();
                transaction.Commit();

                CurrentCar.IsOwned = true;

                OnPropertyChanged(nameof(PlayerMoney));
                OnPropertyChanged(nameof(IsCurrentCarOwned));
                OnPropertyChanged(nameof(CanBuyCurrentCar));
                RaiseCommandStates();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private void SelectCar()
        {
            if (!CanSelectCar)
                return;

            SetSelectedCar(CurrentCar);
        }

        private void SetSelectedCar(Car car)
        {
            using var context = new GameDbContext();

            // Оновлення вибраної машини в базі
            var dbPlayer = context.PlayerProfiles.First(p => p.PlayerProfileId == Player.PlayerProfileId);
            dbPlayer.SelectedCarId = car.Id;
            context.SaveChanges();

            // Оновлення локального профілю гравця
            Player.SelectedCarId = car.Id;

            // Оновлення позначки вибраної машини
            foreach (var c in AvailableCars)
                c.IsSelected = (c.Id == car.Id);

            // Застосування вибраної машини до цього ViewModel
            CurrentCar = car;

            // Повідомлення прив’язаних властивостей
            OnPropertyChanged(nameof(IsCurrentCarOwned));
            OnPropertyChanged(nameof(CanBuyCurrentCar));
            OnPropertyChanged(nameof(IsCurrentCarSelected));
            RaiseCommandStates();

            // 🧠 Синхронізація з GameSession (глобальний стан гри)
            GameSession.Instance.CurrentPlayer.SelectedCarId = car.Id;
            GameSession.Instance.CurrentCar = car;

            // (опційно) Якщо GameViewModel або інші ViewModel мають OnPropertyChanged-залежності — варто тригернути їх теж
        }


        private bool CanBuyCar => CanBuyCurrentCar;
        private bool CanSelectCar => CurrentCar != null && CurrentCar.IsOwned;

        private void ShowPreviousCar()
        {
            if (_currentCarIndex <= 0) return;

            _currentCarIndex--;
            RefreshCarView();
            RaiseNavigationCommands();
        }

        private void ShowNextCar()
        {
            if (_currentCarIndex >= AvailableCars.Count - 1) return;

            _currentCarIndex++;
            RefreshCarView();
            RaiseNavigationCommands();
        }

        private void RefreshCarView()
        {
            if (AvailableCars.Count > 0)
                CurrentCar = AvailableCars[_currentCarIndex];
        }

        private void RaiseCommandStates()
        {
            ((RelayCommand)BuyCarCommand).NotifyCanExecuteChanged();
            ((RelayCommand)SelectCarCommand).NotifyCanExecuteChanged();
            RaiseNavigationCommands();
        }

        private void RaiseNavigationCommands()
        {
            ((RelayCommand)PreviousCarCommand).NotifyCanExecuteChanged();
            ((RelayCommand)NextCarCommand).NotifyCanExecuteChanged();
        }
    }
}
