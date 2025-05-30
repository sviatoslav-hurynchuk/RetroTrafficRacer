using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using RetroTrafficRacer.Data;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        private readonly GameDbContext _db = new();
        private readonly Random _random = new();
        private readonly Stopwatch _stopwatch = new();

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

        public ObservableCollection<TrafficCar> Traffic { get; set; } = new();
        public Road Road { get; } = new() { Speed = 2 };
        public PlayerCar Player { get; set; }

        private double _elapsedGameTime = 0;
        private int _frameCount = 0;
        private double _totalFrameTime = 0;

        public GameViewModel()
        {
            CurrentDifficulty = GameSettings.Instance.CurrentDifficulty;

            InitializePlayerCar();
            InitializeCommands();
            InitializeTraffic();

            _stopwatch.Start();
            CompositionTarget.Rendering += GameLoop;
        }

        #region Player Initialization

        private void InitializePlayerCar()
        {
            int selectedCarId = GameSession.Instance.CurrentPlayer?.SelectedCarId ?? -1;

            // Отримуємо автомобіль із бази даних без відстеження (read-only)
            var selectedCar = _db.Cars.AsNoTracking().FirstOrDefault(c => c.Id == selectedCarId);

            if (selectedCar == null)
            {
                // Вибираємо перший автомобіль як fallback
                selectedCar = _db.Cars.AsNoTracking().FirstOrDefault();

                if (selectedCar != null && GameSession.Instance.CurrentPlayer != null)
                {
                    GameSession.Instance.CurrentPlayer.SelectedCarId = selectedCar.Id;

                    // Оновлюємо профіль гравця у базі
                    var trackedPlayer = _db.PlayerProfiles.Find(GameSession.Instance.CurrentPlayer.PlayerProfileId);
                    if (trackedPlayer != null)
                    {
                        trackedPlayer.SelectedCarId = selectedCar.Id;
                        _db.SaveChanges();
                    }
                }
            }

            Player = new PlayerCar
            {
                PositionX = 200,
                PositionY = 400,
                Width = 62,
                Height = 124,
                Speed = 1,
                ImageSource = selectedCar?.ImageSource ?? "../Assets/DefaultCar.png"
            };
        }


        #endregion

        #region Commands

        public ICommand MoveLeftCommand { get; private set; }
        public ICommand MoveRightCommand { get; private set; }
        public ICommand RestartViewCommand { get; private set; }
        public ICommand ShowMenuCommand { get; private set; }
        public ICommand TogglePauseCommand { get; private set; }


        public event Action RestartRequested;
        public event Action ShowMenuRequested;

        private void InitializeCommands()
        {
            MoveLeftCommand = new RelayCommand(Player.MoveLeft);
            MoveRightCommand = new RelayCommand(Player.MoveRight);
            RestartViewCommand = new RelayCommand(() => RestartRequested?.Invoke());
            ShowMenuCommand = new RelayCommand(() => ShowMenuRequested?.Invoke());
            TogglePauseCommand = new RelayCommand(TogglePause);
        }

        #endregion

        #region Game Loop and State

        
        private string _gameOverMessage;
        public string GameOverMessage
        {
            get => _gameOverMessage;
            set => SetProperty(ref _gameOverMessage, value);
        }

        private bool _isNewRecord;
        public bool IsNewRecord
        {
            get => _isNewRecord;
            set => SetProperty(ref _isNewRecord, value);
        }

        private int _earnedMoney;
        public int EarnedMoney
        {
            get => _earnedMoney;
            set => SetProperty(ref _earnedMoney, value);
        }
        private int _currentMoney;
        public int CurrentMoney
        {
            get => _currentMoney;
            set => SetProperty(ref _currentMoney, value);
        }



        private void CalculateReward()
        {
            double baseReward = _elapsedGameTime + OvertakeCount;
            double difficultyMultiplier = GetDifficultyMultiplier(CurrentDifficulty); // Easy: 1.0, Medium: 1.5, Hard: 2.0
            EarnedMoney = (int)(baseReward * difficultyMultiplier);
        }
        private double GetDifficultyMultiplier(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => 1.0,
                Difficulty.Medium => 1.5,
                Difficulty.Hard => 2.0,
                _ => 1.0
            };
        }


        private Visibility _gameOverVisibility = Visibility.Collapsed;
        public Visibility IsGameOverVisibility
        {
            get => _gameOverVisibility;
            set => SetProperty(ref _gameOverVisibility, value);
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
        private bool _isPaused;
        public bool IsPaused
        {
            get => _isPaused;
            set{
                if (SetProperty(ref _isPaused, value))
                {
                    PauseOverlayVisibility = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }
        
        private Visibility _pauseOverlayVisibility = Visibility.Collapsed;
        public Visibility PauseOverlayVisibility
        {
            get => _pauseOverlayVisibility;
            set => SetProperty(ref _pauseOverlayVisibility, value);
        }

        private void TogglePause()
        {
            IsPaused = !IsPaused;
        }

        private Difficulty _currentDifficulty;
        public Difficulty CurrentDifficulty
        {
            get => _currentDifficulty;
            set => SetProperty(ref _currentDifficulty, value);
        }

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

        private void GameLoop(object? sender, EventArgs e)
        {
            if (IsPaused) return;

            _stopwatch.Stop();
            var frameTime = _stopwatch.Elapsed.TotalSeconds;
            _stopwatch.Restart();

            _elapsedGameTime += frameTime;

            UpdateTraffic();
            Road.Update();
            CheckCollisions();
            UpdateFps(frameTime);
        }

        #endregion

        #region Traffic and Collision

        private void InitializeTraffic()
        {
            Traffic.Add(new TrafficCar { PositionX = 53, PositionY = -150, Speed = 1, Width = 75, Height = 150 });
            Traffic.Add(new TrafficCar { PositionX = 327, PositionY = -300, Speed = 1, Width = 75, Height = 150 });
            Traffic.Add(new TrafficCar { PositionX = 327, PositionY = -600, Speed = 1, Width = 75, Height = 150 });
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
                    OvertakeCount += 10;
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

        private void CheckCollisions()
        {
            var playerBounds = Player.GetBounds();

            foreach (var car in Traffic)
            {
                if (playerBounds.IntersectsWith(car.GetBounds()))
                {
                    OnCollision();
                    return;
                }
            }

            if (Player.PositionX < RoadLeftBoundary || Player.PositionX + Player.Width > RoadRightBoundary)
            {
                OnCollision();
            }
        }

        private void OnCollision()
        {
            CalculateReward();

            int finalReward = EarnedMoney;
            IsNewRecord = false;

            var currentPlayer = GameSession.Instance.CurrentPlayer;
            if (currentPlayer == null) return;

            // Отримати попередній рекорд на цій складності
            var bestScore = _db.ScoreEntries
                .Where(s => s.PlayerProfileId == currentPlayer.PlayerProfileId && s.Difficulty == CurrentDifficulty)
                .OrderByDescending(s => s.Score)
                .Select(s => s.Score)
                .FirstOrDefault();

            if (OvertakeCount > bestScore)
            {
                // Новий рекорд – додати 25% до винагороди
                int bonus = (int)(EarnedMoney * 0.25);
                finalReward += bonus;
                IsNewRecord = true;
                GameOverMessage = $"Зароблені гроші: {EarnedMoney} + {bonus} (новий рекорд!)";
            }
            else
            {
                GameOverMessage = $"Зароблені гроші: {EarnedMoney}";
            }

            // Оновити гроші в профілі
            currentPlayer.Money += finalReward;
            CurrentMoney = currentPlayer.Money;

            SavePlayerProfile();

            SaveScore(OvertakeCount, CurrentDifficulty);
            EarnedMoney = finalReward;

            IsGameOver = true;
            CompositionTarget.Rendering -= GameLoop;
        }

        private void SavePlayerProfile()
        {
            using (var context = new GameDbContext())
            {
                var player = context.PlayerProfiles.FirstOrDefault(p => p.PlayerProfileId == GameSession.Instance.CurrentPlayer.PlayerProfileId);
                if (player != null)
                {
                    player.Money = GameSession.Instance.CurrentPlayer.Money;
                    player.SelectedCarId = GameSession.Instance.CurrentPlayer.SelectedCarId;
                    context.SaveChanges();
                }
            }
        }

        private void ResetCarPosition(TrafficCar car)
        {
            int oldLane = GetLaneFromX(car.PositionX);
            if (oldLane != -1) lanesOccupied[oldLane] = false;

            var freeLanes = Enumerable.Range(0, lanesOccupied.Length).Where(i => !lanesOccupied[i]).ToList();
            if (freeLanes.Count == 0) return;

            int newLane = freeLanes[_random.Next(freeLanes.Count)];
            car.PositionX = GetXPositionFromLane(newLane);
            car.PositionY = -_random.Next(100, 400);

            if (_elapsedGameTime > 3)
                ApplyDifficultySettings(car);

            car.ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)];
            lanesOccupied[newLane] = true;
        }

        #endregion

        #region Difficulty, Score, Utils

        private void ApplyDifficultySettings(TrafficCar car)
        {
            switch (CurrentDifficulty)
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

        private void SaveScore(int score, Difficulty difficulty)
        {
            var currentPlayer = GameSession.Instance.CurrentPlayer;
            if (currentPlayer == null) return;

            var scoreEntry = new ScoreEntry
            {
                PlayerProfileId = currentPlayer.PlayerProfileId,   // встановлюємо зв'язок з гравцем
                Score = score,
                Difficulty = difficulty,
                DateAchieved = DateTime.Now
            };

            _db.ScoreEntries.Add(scoreEntry);
            _db.SaveChanges();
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

        #endregion
    }
}
