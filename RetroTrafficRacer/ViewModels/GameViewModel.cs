using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private bool[] lanesOccupied = new bool[3]; 
        private Random _random = new Random();

        private readonly Stopwatch _stopwatch = new Stopwatch();
        private int _frameCount = 0;
        private double _totalFrameTime = 0;
        private double _averageFps;

        public double AverageFps
        {
            get => _averageFps;
            set => SetProperty(ref _averageFps, value);
        }

        private int _overtakeCount=-1;
        private bool overtakeLock=false;
        public int OvertakeCount
        {
            get => _overtakeCount;
            set => SetProperty(ref _overtakeCount, value);
        }
        public PlayerCar Player { get; set; } = new PlayerCar { PositionX = 200, PositionY = 400 };
        public ObservableCollection<TrafficCar> Traffic { get; set; } = new ObservableCollection<TrafficCar>();

        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }

        public event Action ShowMenuRequested;

        public ICommand ShowMenuCommand { get; }
        private void OnShowMenuRequested()
        {
            // Викликаємо подію, яку обробляє MainViewModel
            ShowMenuRequested?.Invoke();
        }
        public GameViewModel()
        {
            ShowMenuCommand = new RelayCommand(OnShowMenuRequested);
            MoveLeftCommand = new RelayCommand(Player.MoveLeft);
            MoveRightCommand = new RelayCommand(Player.MoveRight);

            Traffic.Add(new TrafficCar { PositionX = 53, PositionY = -150, Speed = 3 }); 
            Traffic.Add(new TrafficCar { PositionX = 327, PositionY = -300, Speed = 4 });
            Traffic.Add(new TrafficCar { PositionX = 327, PositionY = -600, Speed = 5 });
            _stopwatch.Start();

            System.Windows.Media.CompositionTarget.Rendering += GameLoop;
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            _stopwatch.Stop(); 
            var frameTime = _stopwatch.Elapsed.TotalSeconds;
            Debug.WriteLine($"Frame time: {frameTime:F4} s");
            _stopwatch.Restart(); 

          
                foreach (var car in Traffic)
                {
                    car.MoveDown();

                    if(car.PositionY < Player.PositionY && !overtakeLock)
                    {
                        OvertakeCount++; 
                    overtakeLock = true;
                    }
                   if (car.PositionY > 600)
                    {
                        ResetCarPosition(car);
                        overtakeLock = false;
                    }

            }
            _frameCount++;
            _totalFrameTime += frameTime;

            if (_totalFrameTime >= 1.0) 
            {
                AverageFps = _frameCount / _totalFrameTime;
                _frameCount = 0;
                _totalFrameTime = 0;
            }
        }
        private void ResetCarPosition(TrafficCar car)
        {
            // Звільняємо стару смугу
            int oldLane = GetLaneFromX(car.PositionX);
            if (oldLane != -1)
                lanesOccupied[oldLane] = false;

            // Знаходимо вільні смуги
            var freeLanes = new List<int>();
            for (int i = 0; i < lanesOccupied.Length; i++)
            {
                if (!lanesOccupied[i])
                    freeLanes.Add(i);
            }

            if (freeLanes.Count == 0)
            {
                Debug.WriteLine("Немає вільних смуг!");
                return;
            }

            int newLane = freeLanes[_random.Next(freeLanes.Count)];
            car.PositionX = GetXPositionFromLane(newLane); 
            car.PositionY = -_random.Next(100, 400);        

            car.Speed = _random.Next(3, 7); 
            lanesOccupied[newLane] = true;
        }
        private int GetXPositionFromLane(int lane)
        {
            switch (lane)
            {
                case 0: return 53;
                case 1: return 190;
                case 2: return 327;
                default: return 53;
            }
        }

        private int GetLaneFromX(double posX)
        {
            if (Math.Abs(posX - 53) < 20) return 0;
            if (Math.Abs(posX - 190) < 20) return 1;
            if (Math.Abs(posX - 327) < 20) return 2;
            return -1; // якщо не знайдено
        }

    }
}
