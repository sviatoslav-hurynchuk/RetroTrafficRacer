using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using CommunityToolkit.Mvvm.Input;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;
using RetroTrafficRacer.Views;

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
        private const double RoadLeftBoundary = 0;   
        private const double RoadRightBoundary = 450; 

        private readonly bool[] lanesOccupied = new bool[3];
        private readonly Random _random = new();
        private readonly Stopwatch _stopwatch = new();
        private double _elapsedGameTime = 0;

        private int _frameCount = 0;
        private double _totalFrameTime = 0;
        private double _averageFps;
        private Difficulty _currentDifficulty;
        public Difficulty CurrentDifficulty
        {
            get => _currentDifficulty;
            set
            {
                _currentDifficulty = value;
                OnPropertyChanged();
            }
        }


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

        private readonly GameDbContext _db = new(); // або передай через DI


        public PlayerCar Player { get; set; } = new PlayerCar { PositionX = 200, PositionY = 400, Width = 75, Height= 150};
        public ObservableCollection<TrafficCar> Traffic { get; set; } = new();
        public Road Road { get; } = new Road { Speed = 2};

        public ICommand RestartViewCommand { get; }
        public ICommand ShowMenuCommand { get; }
        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }

        public event Action RestartRequested;
        public event Action ShowMenuRequested;

        public GameViewModel()
        {
            CurrentDifficulty = GameSettings.Instance.CurrentDifficulty;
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

        private void SaveScore(int score, Difficulty difficulty)
        {
            var currentPlayer = GameSession.CurrentPlayer; // якщо ти зберігаєш гравця тут
            if (currentPlayer == null) return;

            var scoreEntry = new ScoreEntry
            {
                PlayerName = currentPlayer.PlayerName,
                Score = score,
                Difficulty = difficulty,
                DateAchieved = DateTime.Now
            };

            _db.ScoreEntries.Add(scoreEntry);
            _db.SaveChanges();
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

            // Колізія з трафіком
            foreach (var car in Traffic)
            {
                var carBounds = car.GetBounds();
                if (playerBounds.IntersectsWith(carBounds))
                {
                    OnCollision();
                    return;
                }
            }

            // Колізія з краєм дороги
            if (Player.PositionX < RoadLeftBoundary || Player.PositionX + Player.Width > RoadRightBoundary)
            {
                Debug.WriteLine("Гравець вийшов за межі дороги!");
                OnCollision();
            }
        }

        private void OnCollision()
        {
            SaveScore(OvertakeCount, CurrentDifficulty);

            Debug.WriteLine("Зіткнення!");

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

            if (_elapsedGameTime > 3)
            {
                ApplyDifficultySettings(car);
            }

            car.ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)];
            lanesOccupied[newLane] = true;
        }

        private void ApplyDifficultySettings(TrafficCar car)
        {
            switch (GameSettings.Instance.CurrentDifficulty)
            {
                case Difficulty.Easy:
                    car.Speed = _random.Next(2, 4);
                    Road.Speed = 4;
                    break;
                case Difficulty.Medium:
                    car.Speed = _random.Next(3, 5);
                    Road.Speed = 6;
                    break;
                case Difficulty.Hard:
                    car.Speed = _random.Next(5, 6);
                    Road.Speed = 8;
                    break;
            }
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
