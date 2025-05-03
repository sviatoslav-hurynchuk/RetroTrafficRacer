using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private readonly List<string> _trafficTextures = new()
        {
            "../Assets/Chrysler.png",
            "../Assets/ChryslerConvertible.png",
            "../Assets/Lincoln.png",
                        "../Assets/BrownCruiser.png",
                        "../Assets/YellowCruiser.png"
        };

        private readonly bool[] lanesOccupied = new bool[3];
        private readonly Random _random = new();
        private readonly Stopwatch _stopwatch = new();
        private double _elapsedGameTime = 0;

        private int _frameCount = 0;
        private double _totalFrameTime = 0;
        private double _averageFps;

        public double AverageFps
        {
            get => _averageFps;
            set => SetProperty(ref _averageFps, value);
        }

        private int _overtakeCount = -1;
        private bool overtakeLock = false;
        private bool bumperOvertakeLock = false;

        public int OvertakeCount
        {
            get => _overtakeCount;
            set => SetProperty(ref _overtakeCount, value);
        }

        private int _bumperOvertakeCount = -1;
        public int BumperOvertakeCount
        {
            get => _bumperOvertakeCount;
            set => SetProperty(ref _bumperOvertakeCount, value);
        }
        private bool _isGameOver;
        public bool IsGameOver
        {
            get => _isGameOver;
            set
            {
                if (SetProperty(ref _isGameOver, value))
                {
                    IsGameOverVisibility = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }


        private Visibility _gameOverVisibility = Visibility.Collapsed;
        public Visibility IsGameOverVisibility
        {
            get => _gameOverVisibility;
            set => SetProperty(ref _gameOverVisibility, value);
        }

      

        public PlayerCar Player { get; set; } = new PlayerCar { PositionX = 200, PositionY = 400, Width = 75, Height= 150};
        public ObservableCollection<TrafficCar> Traffic { get; set; } = new();
        public Road Road { get; } = new Road();

        public ICommand RestartViewCommand { get; }
        public ICommand ShowMenuCommand { get; }
        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }

        public event Action RestartRequested;
        public event Action ShowMenuRequested;

        public GameViewModel()
        {
            MoveLeftCommand = new RelayCommand(Player.MoveLeft);
            MoveRightCommand = new RelayCommand(Player.MoveRight);
            ShowMenuCommand = new RelayCommand(() => ShowMenuRequested?.Invoke());
            RestartViewCommand = new RelayCommand(() => RestartRequested?.Invoke());

            Traffic.Add(new TrafficCar { PositionX = 53, PositionY = -150, Speed = 1, Width = 75, Height = 150 });
            Traffic.Add(new TrafficCar { PositionX = 327, PositionY = -300, Speed = 1, Width = 75, Height = 150 });
            Traffic.Add(new TrafficCar { PositionX = 327, PositionY = -600, Speed = 1, Width = 75, Height = 150 });

            _stopwatch.Start();
            System.Windows.Media.CompositionTarget.Rendering += GameLoop;
        }
     
        private void GameLoop(object? sender, EventArgs e)
        {
            _stopwatch.Stop();
            var frameTime = _stopwatch.Elapsed.TotalSeconds;
            _stopwatch.Restart();
            _elapsedGameTime += frameTime; 


            UpdateTraffic();
            Road.Update();
            CheckCollisions();
            UpdateDifficulty();
            UpdateFps(frameTime);
        }


       

        private void UpdateTraffic()
        {
            foreach (var car in Traffic)
            {
                car.MoveDown();

                if (car.PositionY < Player.PositionY && !overtakeLock)
                {
                    OvertakeCount++;
                    overtakeLock = true;
                }  
                if (car.PositionX == Player.PositionX && !bumperOvertakeLock)
                {
                    OvertakeCount+=10;
                    bumperOvertakeLock = true;
                }


                if (car.PositionY > 800)
                {
                    ResetCarPosition(car);
                    overtakeLock = false;
                    bumperOvertakeLock = false;

                }
            }
        }

        private void UpdateDifficulty()
        {
         
        }

        private void CheckCollisions()
        {
            var playerBounds = Player.GetBounds();

            foreach (var car in Traffic)
            {
                var carBounds = car.GetBounds();
                if (playerBounds.IntersectsWith(carBounds))
                {
                    OnCollision(); // метод, який викликається при зіткненні
                    break;
                }
            }
        }
        private void OnCollision()
        {
            System.Diagnostics.Debug.WriteLine("Зіткнення!");

            IsGameOverVisibility = Visibility.Visible;
            IsGameOver = true;


            System.Windows.Media.CompositionTarget.Rendering -= GameLoop;
        }

        private void UpdateFps(double frameTime)
        {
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
            int oldLane = GetLaneFromX(car.PositionX);
            if (oldLane != -1)
                lanesOccupied[oldLane] = false;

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
            if (_elapsedGameTime > 10)
                car.Speed = _random.Next(2, 4);
            else if (_elapsedGameTime > 3)
                car.Speed = 3; 
            else
                car.Speed = 1;
            car.ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)];
            lanesOccupied[newLane] = true;
        }
       
        private int GetXPositionFromLane(int lane) =>
            lane switch
            {
                0 => 53,
                1 => 190,
                2 => 327,
                _ => 53
            };

        private int GetLaneFromX(double posX)
        {
            if (Math.Abs(posX - 53) < 20) return 0;
            if (Math.Abs(posX - 190) < 20) return 1;
            if (Math.Abs(posX - 327) < 20) return 2;
            return -1;
        }
    }
}
