using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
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

        private readonly List<double> _lanePositions = new() { 53, 190, 327 };

        public Road Road { get; } = new() { Speed = 2 };
        public PlayerCar Player { get; set; }
       

        private double _elapsedGameTime = 0;
        private int _frameCount = 0;
        private double _totalFrameTime = 0;

        private double _lastPlayerX;
        private DateTime _lastMovementTime;
        private readonly TimeSpan _idleThreshold = TimeSpan.FromSeconds(4); // скільки секунд без руху — вважаємо завис
        private readonly double _movementTolerance = 0; // допустимий дрібний рух (наприклад, вібрація)

        public GameViewModel()
        {
            CurrentDifficulty = GameSettings.Instance.CurrentDifficulty;

            InitializePlayerCar();
            InitializeCommands();
            InitializeTrafficPool();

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
                Speed = 3, // Використовуємо MaxSpeed як Speed
                MaxSpeed = selectedCar?.MaxSpeed ?? 3, // Використовуємо MaxSpeed як Speed
                TurnSpeed = selectedCar?.TurnSpeed ?? 1, // Використовуємо TurnAbility як TurnSpeed
                HasSecondLife = selectedCar?.HasSecondLife ?? false,
                ImageSource = selectedCar?.ImageSource ?? "../Assets/Countach.png"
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
            if (!IsGameOver)IsPaused = !IsPaused;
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

        private double _overtakeCount = 0;
        private bool overtakeLock = false;
        private bool bumperOvertakeLock = false;

        public double OvertakeCount
        {
            get => _overtakeCount;
            set => SetProperty(ref _overtakeCount, value);
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            if (IsPaused) return;

            _stopwatch.Stop();
            var frameTime = _stopwatch.Elapsed.TotalSeconds;
            _stopwatch.Restart();

            _elapsedGameTime += frameTime;
            Player.SpeedInKm = Player.Speed * 15;

            // КРОК 5: Обробка натискань
            if (Keyboard.IsKeyDown(Key.W)) // або твоя кнопка
                Player.Accelerate(0.1);
            else if (Keyboard.IsKeyDown(Key.S)) // або твоя кнопка
                Player.Decelerate(0.05);


          

            UpdateTraffic();
            Road.Update(Player.Speed);
            CheckCollisions();
            CheckPlayerIdle();
            UpdateFps(frameTime);
            HandleInvincibility(frameTime);
        }
        private void CheckPlayerIdle()
        {
            if (Math.Abs(Player.PositionX - _lastPlayerX) > _movementTolerance)
            {
                // Гравець рухається
                Debug.WriteLine($"Player moved: ΔY = {Math.Abs(Player.PositionX - _lastPlayerX)}");

                _lastMovementTime = DateTime.Now;
                _lastPlayerX = Player.PositionX;
            }
            else
            {
                // Якщо пройшло достатньо часу без руху — спавнити "карателя"
                if (DateTime.Now - _lastMovementTime > _idleThreshold)
                {
                    SpawnPunisherCar(Player.PositionX, -150);
                    _lastMovementTime = DateTime.Now.AddSeconds(5); // Щоб не спавнився постійно
                }
            }
        }
        private void SpawnPunisherCar(double x, double y)
        {
            var punisher = new TrafficCar
            {
                PositionX = x,
                PositionY = y - 600, // спавн вище, щоб їхав зверху
                Speed = -1, // досить швидко
                Width = 75,
                Height = 150,
                ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)], // або окрема текстура-каратель
                RotationAngle = 180 // Головне!

            };

            Traffic.Add(punisher);
        }

        #endregion

        #region Traffic and Collision

        private int PoolSize = 6;
        private double MinVerticalSpacing = 370;
        public ObservableCollection<TrafficCar> Traffic { get; private set; } = new();

        private void InitializeTrafficPool()
        {
            InitializePoolSize();
            Traffic.Clear();
            int spacing = 200; // Відстань між машинами по Y
            for (int i = 0; i < PoolSize; i++)
            {
                var car = new TrafficCar
                {
                    PositionX = _lanePositions[_random.Next(_lanePositions.Count)],
                    PositionY = -150 - i * spacing, // рівномірне розташування по Y
                    Speed = _random.Next(1, 4),
                    Width = 75,
                    Height = 150,
                    ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)]
                };
                Traffic.Add(car);
            }

            ActivateInitialTraffic(10);
        }
        public void InitializePoolSize()
        {
            PoolSize = CurrentDifficulty switch
            {
                Difficulty.Easy => 4,
                Difficulty.Medium => 8,
                Difficulty.Hard => 12,
                _ => 6
            };
        }
        private void ActivateInitialTraffic(int count)
        {
            int maxAttempts = 100;
            int activated = 0;
            int attempts = 0;

            while (activated < count && attempts < maxAttempts)
            {
                var car = Traffic.FirstOrDefault(c => c.PositionY == -150); // ще не активований
                if (car == null) break;

                double newX = _lanePositions[_random.Next(_lanePositions.Count)];
                double newY = -_random.Next(300, 1200);

                car.PositionX = newX;
                car.PositionY = newY;

                var bounds = car.GetBounds();
                bool overlaps = Traffic.Any(other =>
                    other != car &&
                    Math.Abs(other.PositionY - car.PositionY) < MinVerticalSpacing &&
                    other.GetBounds().IntersectsWith(bounds));

                if (!overlaps)
                {
                    car.Speed = _random.Next(1, 4);
                    car.ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)];
                    activated++;
                }

                attempts++;
            }
        }

        private const double MinGap = 180; // мінімальна відстань по Y між машинами

        private void UpdateTraffic()
        {
            foreach (var car in Traffic.ToList())
            {
                // Знайти авто безпосередньо попереду в тій же смузі (lane)
                var carAhead = Traffic
                    .Where(other => other != car && other.PositionX == car.PositionX && other.PositionY < car.PositionY)
                    .OrderByDescending(other => other.PositionY)
                    .FirstOrDefault();

                if (carAhead != null)
                {
                    double gap = car.PositionY - carAhead.PositionY;

                    if (gap < MinGap)
                    {
                        // Якщо занадто близько - зменшити швидкість, щоб не накладатися
                        car.Speed = Math.Min(car.Speed, carAhead.Speed);
                    }
                    else
                    {
                        // Можна плавно збільшувати швидкість до базової
                        car.Speed = Math.Min(car.Speed + 0.1, 3); // наприклад
                    }
                }

                car.UpdatePosition(Player.Speed);

                if (car.PositionY < Player.PositionY && !overtakeLock)
                {
                    OvertakeCount += Player.Speed;
                    overtakeLock = true;
                }

                if (car.PositionX == Player.PositionX && !bumperOvertakeLock)
                {
                    OvertakeCount += 10+Player.Speed;
                    bumperOvertakeLock = true;
                }

                if (car.PositionY > 1000)
                {
                    TryRespawnTrafficCarFromPool(car);
                    overtakeLock = false;
                    bumperOvertakeLock = false;
                }
            }
        }


        private void TryRespawnTrafficCarFromPool(TrafficCar car)
        {
            int maxAttempts = 10;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                double newX = _lanePositions[_random.Next(_lanePositions.Count)];
                double newY = -_random.Next(500, 1200);

                car.PositionX = newX;
                car.PositionY = newY;

                var bounds = car.GetBounds();
                bool overlaps = Traffic.Any(other =>
                    other != car &&
                    Math.Abs(other.PositionY - car.PositionY) < MinVerticalSpacing &&
                    other.GetBounds().IntersectsWith(bounds));

                if (!overlaps)
                {
                    car.Speed = _random.Next(1, 4);
                    car.ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)];
                    return;
                }
            }

            car.PositionY = -150; // відправити назад в "резерв"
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
        private bool _usedSecondLife = false;
        private double _invincibilityTime = 0;
        private const double InvincibilityDuration = 3.0;
        private double _blinkTimer = 0;
        private const double BlinkInterval = 0.2;
        private bool _isVisible = true;
        private string _originalImageSource; // Зберігає оригінальну текстуру

        private void OnCollision()
        {
            if (Player.IsInvincible)
                return;

            if (Player.HasSecondLife && !_usedSecondLife)
            {
                ActivateSecondLife();
                return;
            }

            CalculateReward();

            int finalReward = EarnedMoney;
            IsNewRecord = false;

            var currentPlayer = GameSession.Instance.CurrentPlayer;
            if (currentPlayer == null) return;

            var bestScore = _db.ScoreEntries
                .Where(s => s.PlayerProfileId == currentPlayer.PlayerProfileId && s.Difficulty == CurrentDifficulty)
                .OrderByDescending(s => s.Score)
                .Select(s => s.Score)
                .FirstOrDefault();

            if (OvertakeCount > bestScore)
            {
                int bonus = (int)(EarnedMoney * 0.25);
                finalReward += bonus;
                IsNewRecord = true;
                GameOverMessage = $"Зароблені гроші: {EarnedMoney} + {bonus} (новий рекорд!)";
            }
            else
            {
                GameOverMessage = $"Зароблені гроші: {EarnedMoney}";
            }

            currentPlayer.Money += finalReward;
            CurrentMoney = currentPlayer.Money;

            SavePlayerProfile();
            SaveScore(OvertakeCount, CurrentDifficulty);
            EarnedMoney = finalReward;

            IsGameOver = true;
            CompositionTarget.Rendering -= GameLoop;
        }

        private void ActivateSecondLife()
        {
            _usedSecondLife = true;
            Player.IsInvincible = true;
            _invincibilityTime = InvincibilityDuration;
            _blinkTimer = 0;
            _isVisible = true;

            _originalImageSource = Player.ImageSource;

            // Відкотити трохи назад
            Player.PositionY -= 20;
        }
        private void HandleInvincibility(double deltaTime)
        {
            if (!Player.IsInvincible)
                return;

            _invincibilityTime -= deltaTime;
            _blinkTimer += deltaTime;

            if (_blinkTimer >= BlinkInterval)
            {
                _isVisible = !_isVisible;
                Player.ImageSource = _isVisible ? _originalImageSource : null;
                _blinkTimer = 0;
            }

            if (_invincibilityTime <= 0)
            {
                Player.IsInvincible = false;
                Player.ImageSource = _originalImageSource;
            }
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

        #endregion

        #region Difficulty, Score, Utils

        private void SaveScore(double score, Difficulty difficulty)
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
        #endregion
    }
}
