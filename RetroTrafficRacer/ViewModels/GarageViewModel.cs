using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class GarageViewModel : BaseViewModel
    {
        private readonly GameDbContext _context;
        private int _currentCarIndex;

        public PlayerProfile Player { get; }
        public ObservableCollection<PlayerCar> AvailableCars { get; }

        private PlayerCar _currentCar;
        public PlayerCar CurrentCar
        {
            get => _currentCar;
            set
            {
                _currentCar = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CarInfo));
                OnPropertyChanged(nameof(IsCurrentCarOwned));
                OnPropertyChanged(nameof(CarName));
                ((RelayCommand)BuyCarCommand).NotifyCanExecuteChanged();
                ((RelayCommand)SelectCarCommand).NotifyCanExecuteChanged();
            }
        }

        public int PlayerMoney => Player.Money;
        public string CarInfo => CurrentCar?.CarInfo ?? string.Empty;
        public string CarName => CurrentCar?.Name ?? string.Empty;
        public bool IsCurrentCarOwned => CurrentCar?.IsOwned ?? false;

        public ICommand BuyCarCommand { get; }
        public ICommand SelectCarCommand { get; }
        public ICommand PreviousCarCommand { get; }
        public ICommand NextCarCommand { get; }
        public ICommand BackToMenuCommand { get; }

        public event Action? ReturnToMenuRequested;

        public GarageViewModel(PlayerProfile playerProfile)
        {
            _context = new GameDbContext();
            Player = playerProfile;

            var allCars = _context.Cars.ToList();
            AvailableCars = new ObservableCollection<PlayerCar>(
                allCars.Select(car => new PlayerCar
                {
                    Id = car.Id,
                    Name = car.Name,
                    Price = car.Price,
                    ImageSource = car.ImageSource,
                    IsOwned = Player.OwnedCars?.Any(c => c.Id == car.Id) ?? false,
                    CarInfo = $"Type: {car.CarType}, Info: {car.CarInfo}, Price: {car.Price}$"
                })
            );

            _currentCarIndex = 0;

            BuyCarCommand = new RelayCommand(BuyCar, CanBuyCar);
            SelectCarCommand = new RelayCommand(SelectCar, CanSelectCar);
            PreviousCarCommand = new RelayCommand(ShowPreviousCar);
            NextCarCommand = new RelayCommand(ShowNextCar);
            BackToMenuCommand = new RelayCommand(() => ReturnToMenuRequested?.Invoke());

            RefreshCarView();
        }

        private void BuyCar()
        {
            if (CurrentCar == null || CurrentCar.IsOwned || Player.Money < CurrentCar.Price)
                return;

            Player.Money -= CurrentCar.Price;

            var carEntity = _context.Cars.First(c => c.Id == CurrentCar.Id);
            Player.OwnedCars.Add(carEntity);
            CurrentCar.IsOwned = true;

            _context.SaveChanges();

            OnPropertyChanged(nameof(PlayerMoney));
            OnPropertyChanged(nameof(IsCurrentCarOwned));
            RaiseCommandStates();
        }

        private bool CanBuyCar() =>
            CurrentCar != null && !CurrentCar.IsOwned && Player.Money >= CurrentCar.Price;

        private void SelectCar()
        {
            if (CurrentCar == null) return;

            Player.SelectedCarId = CurrentCar.Id;
            _context.SaveChanges();
        }

        private bool CanSelectCar() =>
            CurrentCar != null && CurrentCar.IsOwned;

        private void ShowPreviousCar()
        {
            if (_currentCarIndex > 0)
            {
                _currentCarIndex--;
                RefreshCarView();
            }
        }

        private void ShowNextCar()
        {
            if (_currentCarIndex < AvailableCars.Count - 1)
            {
                _currentCarIndex++;
                RefreshCarView();
            }
        }

        private void RefreshCarView()
        {
            if (AvailableCars.Any())
                CurrentCar = AvailableCars[_currentCarIndex];
        }

        private void RaiseCommandStates()
        {
            ((RelayCommand)BuyCarCommand).NotifyCanExecuteChanged();
            ((RelayCommand)SelectCarCommand).NotifyCanExecuteChanged();
        }
    }
}
