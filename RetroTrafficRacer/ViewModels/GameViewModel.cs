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
using static RetroTrafficRacer.ViewModels.MainMenuViewModel;

namespace RetroTrafficRacer.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
       
        private readonly GameDbContext _db = new();
        private readonly Random _random = new();
        private readonly Stopwatch _stopwatch = new();
        private readonly Stopwatch _stopwatch2 = new();

        private readonly List<string> _trafficTextures = new()
        {
            "../Assets/Chrysler.png",
            "../Assets/ChryslerConvertible.png",
            "../Assets/Lincoln.png",
            "../Assets/BrownCruiser.png",
            "../Assets/YellowCruiser.png",
            "../Assets/RedCruiser.png"
        };
        private const double RoadLeftBoundary = 0;
        private const double RoadRightBoundary = 440;

        private readonly List<double> _lanePositions = new() { 53, 190, 327 };

        public Road Road { get; } = new();
        public Road Road2 { get; } = new();
        public PlayerCar Player { get; set; }
        public PlayerCar Player2 { get; set; }
        public int PlayerMoney { get; set; }
        public int PlayerMoney2 { get; set; }
        public string PlayerName { get; set; }
        public string PlayerName2 { get; set; }

        private double _elapsedGameTime = 0;
        private double _elapsedGameTime2 = 0;
        private int _frameCount = 0;
        private double _totalFrameTime = 0;
        private int _frameCount2 = 0;
        private double _totalFrameTime2 = 0;

        private double _lastPlayerX;
        private DateTime _lastMovementTime;
        private readonly TimeSpan _idleThreshold = TimeSpan.FromSeconds(4); // скільки секунд без руху — вважаємо завис
        private readonly double _movementTolerance = 0; // допустимий дрібний рух (наприклад, вібрація)

        private double _lastPlayerX2;
        private DateTime _lastMovementTime2;
        private readonly TimeSpan _idleThreshold2 = TimeSpan.FromSeconds(4); // скільки секунд без руху — вважаємо завис
        private readonly double _movementTolerance2 = 0; // допустимий дрібний рух (наприклад, вібрація)
        private GameMode selectedGameMode;
        public GameViewModel(GameMode selectedGameMode1)
        {
            selectedGameMode = selectedGameMode1;
            CurrentDifficulty = GameSettings.Instance.CurrentDifficulty;
            PlayerMoney = GameSession.Instance.CurrentPlayer.Money;
            PlayerName = GameSession.Instance.CurrentPlayer.PlayerName;
            if (selectedGameMode == GameMode.TwoPlayers)
            {
                PlayerMoney2 = GameSession.Instance.CurrentPlayer2.Money;
                PlayerName2 = GameSession.Instance.CurrentPlayer2.PlayerName;
                 InitializePlayerCar();
            InitializeCommands();
            InitializeTrafficPool();
            _stopwatch.Start();
                InitializePlayer2Car();
                InitializeTrafficPool2();
                _stopwatch2.Start();
                IsTwoPlayersMode = true;
                CompositionTarget.Rendering += GameLoop2;
                            CompositionTarget.Rendering += GameLoop;

            }
            else { 
            InitializePlayerCar();
            InitializeCommands();
            InitializeTrafficPool();
            _stopwatch.Start();
            CompositionTarget.Rendering += GameLoop;
        }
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
        private void InitializePlayer2Car()
        {
            int selectedCarId2 = GameSession.Instance.CurrentPlayer2?.SelectedCarId ?? -1;

            // Отримуємо автомобіль із бази даних без відстеження (read-only)
            var selectedCar = _db.Cars.AsNoTracking().FirstOrDefault(c => c.Id == selectedCarId2);

            if (selectedCar == null)
            {
                // Вибираємо перший автомобіль як fallback
                selectedCar = _db.Cars.AsNoTracking().FirstOrDefault();

                if (selectedCar != null && GameSession.Instance.CurrentPlayer2 != null)
                {
                    GameSession.Instance.CurrentPlayer2.SelectedCarId = selectedCar.Id;

                    // Оновлюємо профіль гравця у базі
                    var trackedPlayer = _db.PlayerProfiles.Find(GameSession.Instance.CurrentPlayer2.PlayerProfileId);
                    if (trackedPlayer != null)
                    {
                        trackedPlayer.SelectedCarId = selectedCar.Id;
                        _db.SaveChanges();
                    }
                }
            }

            Player2 = new PlayerCar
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
        private string _gameOverMessage2;
        public string GameOverMessage2
        {
            get => _gameOverMessage2;
            set => SetProperty(ref _gameOverMessage2, value);
        }

        private bool _isNewRecord2;
        public bool IsNewRecord2
        {
            get => _isNewRecord2;
            set => SetProperty(ref _isNewRecord2, value);
        }

        private int _earnedMoney2;
        public int EarnedMoney2
        {
            get => _earnedMoney2;
            set => SetProperty(ref _earnedMoney2, value);
        }
        private int _currentMoney2;
        public int CurrentMoney2
        {
            get => _currentMoney2;
            set => SetProperty(ref _currentMoney2, value);
        }


        private void CalculateReward()
        {
            double baseReward = _elapsedGameTime + OvertakeCount;
            double difficultyMultiplier = GetDifficultyMultiplier(CurrentDifficulty); // Easy: 1.0, Medium: 1.5, Hard: 2.0
            EarnedMoney = (int)(baseReward * difficultyMultiplier);
        }
        private void CalculateReward2()
        {
            double baseReward2 = _elapsedGameTime2 + OvertakeCount2;
            double difficultyMultiplier2 = GetDifficultyMultiplier(CurrentDifficulty); // Easy: 1.0, Medium: 1.5, Hard: 2.0
            EarnedMoney2 = (int)(baseReward2 * difficultyMultiplier2);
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
        private bool _isBothGameOver = false;
        public bool IsBothGameOver
        {
            get => _isBothGameOver;
            set
            {
                if (SetProperty(ref _isBothGameOver, value))
                {
                    IsBothGameOverVisibility = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }
        private Visibility _isBothGameOverVisibility = Visibility.Collapsed;
        public Visibility IsBothGameOverVisibility
        {
            get => _isBothGameOverVisibility;
            set => SetProperty(ref _isBothGameOverVisibility, value);
        }

        private bool _isBothGameOver2;
        public bool IsBothGameOver2
        {
            get => _isBothGameOver2;
            set
            {
                if (SetProperty(ref _isBothGameOver2, value))
                {
                    IsBothGameOverVisibility2 = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }
        private Visibility _isBothGameOverVisibility2 = Visibility.Collapsed;
        public Visibility IsBothGameOverVisibility2
        {
            get => _isBothGameOverVisibility2;
            set => SetProperty(ref _isBothGameOverVisibility2, value);
        }

        private Visibility _gameOverVisibility = Visibility.Collapsed;
        public Visibility IsGameOverVisibility
        {
            get => _gameOverVisibility;
            set => SetProperty(ref _gameOverVisibility, value);
        }
        private Visibility _gameOverVisibility2 = Visibility.Collapsed;
        public Visibility IsGameOverVisibility2
        {
            get => _gameOverVisibility2;
            set => SetProperty(ref _gameOverVisibility2, value);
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
        private bool _isGameOver2;
        public bool IsGameOver2
        {
            get => _isGameOver2;
            set
            {
                if (SetProperty(ref _isGameOver2, value))
                {
                    IsGameOverVisibility2 = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }
        private bool _isPaused;
        public bool IsPaused
        {
            get => _isPaused;
            set
            {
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
        private Visibility _isTwoPlayersVisibility = Visibility.Collapsed;
        public Visibility IsTwoPlayersVisibility
        {
            get => _isTwoPlayersVisibility;
            set => SetProperty(ref _isTwoPlayersVisibility, value);
        }
        private bool _isTwoPlayersMode;
        public bool IsTwoPlayersMode
        {
            get => _isTwoPlayersMode;
            set
            {
                if (SetProperty(ref _isTwoPlayersMode, value))
                {
                    IsTwoPlayersVisibility = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        private void TogglePause()
        {
            if (!IsGameOver) IsPaused = !IsPaused;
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
        private double _averageFps2;
        public double AverageFps2
        {
            get => _averageFps2;
            set => SetProperty(ref _averageFps2, value);
        }

        private double _overtakeCount = 0;
        private bool overtakeLock = false;
        private bool bumperOvertakeLock = false;
        private double _overtakeCount2 = 0;
        private bool overtakeLock2 = false;
        private bool bumperOvertakeLock2 = false;

        public double OvertakeCount
        {
            get => _overtakeCount;
            set => SetProperty(ref _overtakeCount, value);
        }
        public double OvertakeCount2
        {

            get => _overtakeCount2;
            set => SetProperty(ref _overtakeCount2, value);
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
            if (Keyboard.IsKeyDown(Key.A))
                Player.MoveLeft();
            else if (Keyboard.IsKeyDown(Key.D))
                Player.MoveRight();
            if(Keyboard.IsKeyDown(Key.Escape)) IsPaused = !IsPaused;
            UpdateTraffic();
            Road.Update(Player.Speed);
            CheckCollisions();
            CheckPlayerIdle();
            UpdateFps(frameTime);
            HandleInvincibility(frameTime);
        }
        private void GameLoop2(object? sender, EventArgs e)
        {
            if (IsPaused || IsGameOver2) return;

            _stopwatch2.Stop();
            var frameTime2 = _stopwatch2.Elapsed.TotalSeconds;
            _stopwatch2.Restart();

            _elapsedGameTime2 += frameTime2;
         _elapsedGameTime2 += frameTime2;
            Player2.SpeedInKm = Player2.Speed * 15;

            if (Keyboard.IsKeyDown(Key.Up)) // або твоя кнопка
                Player2.Accelerate(0.1);
            else if (Keyboard.IsKeyDown(Key.Down)) // або твоя кнопка
                Player2.Decelerate(0.05);
            if (Keyboard.IsKeyDown(Key.Left))
                Player2.MoveLeft();
            else if (Keyboard.IsKeyDown(Key.Right))
                Player2.MoveRight();

            UpdateTraffic2();
             Road2.Update(Player2.Speed);
          CheckCollisions2();
       CheckPlayerIdle2();
            UpdateFps2(frameTime2);
            HandleInvincibility2(frameTime2);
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
        private void CheckPlayerIdle2()
        {
            if (Math.Abs(Player2.PositionX - _lastPlayerX2) > _movementTolerance2)
            {
                _lastMovementTime2 = DateTime.Now;
                _lastPlayerX2 = Player2.PositionX;
            }
            else
            {
                // Якщо пройшло достатньо часу без руху — спавнити "карателя"
                if (DateTime.Now - _lastMovementTime2 > _idleThreshold2)
                {
                    SpawnPunisherCar2(Player2.PositionX, -150);
                    _lastMovementTime2 = DateTime.Now.AddSeconds(5); // Щоб не спавнився постійно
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
        private void SpawnPunisherCar2(double x, double y)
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

            Traffic2.Add(punisher);
        }
        #endregion

        #region Traffic and Collision

        private int PoolSize = 6;
        private double MinVerticalSpacing = 370;
        public ObservableCollection<TrafficCar> Traffic { get; private set; } = new();
        public ObservableCollection<TrafficCar> Traffic2 { get; private set; } = new();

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
        private void InitializeTrafficPool2()
        {
            InitializePoolSize();
            Traffic2.Clear();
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
                Traffic2.Add(car);
            }

            ActivateInitialTraffic2(10);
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
        private void ActivateInitialTraffic2(int count)
        {
            int maxAttempts2 = 100;
            int activated2 = 0;
            int attempts2 = 0;

            while (activated2 < count && attempts2 < maxAttempts2)
            {
                var car = Traffic2.FirstOrDefault(c => c.PositionY == -150); // ще не активований
                if (car == null) break;

                double newX2 = _lanePositions[_random.Next(_lanePositions.Count)];
                double newY2 = -_random.Next(300, 1200);

                car.PositionX = newX2;
                car.PositionY = newY2;

                var bounds2 = car.GetBounds();
                bool overlaps2 = Traffic2.Any(other =>
                    other != car &&
                    Math.Abs(other.PositionY - car.PositionY) < MinVerticalSpacing &&
                    other.GetBounds().IntersectsWith(bounds2));

                if (!overlaps2)
                {
                    car.Speed = _random.Next(1, 4);
                    car.ImageSource = _trafficTextures[_random.Next(_trafficTextures.Count)];
                    activated2++;
                }

                attempts2++;
            }
        }

        private const double MinGap = 180; // мінімальна відстань по Y між машинами

        private void UpdateTraffic()
        {
            // 1. Групуємо всі машини по смузі (PositionX)
            var laneGroups = Traffic
                .GroupBy(car => car.PositionX)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.PositionY).ToList()); // від найвище до найнижче

            foreach (var car in Traffic)
            {
                if (!laneGroups.TryGetValue(car.PositionX, out var carsInLane))
                    continue;

                // 2. Знаходимо машину попереду (з меншою PositionY)
                var index = carsInLane.IndexOf(car);
                if (index > 0) // є машина перед нами
                {
                    var carAhead = carsInLane[index - 1];
                    double gap = car.PositionY - carAhead.PositionY;

                    if (gap < MinGap)
                        car.Speed = Math.Min(car.Speed, carAhead.Speed);
                    else
                        car.Speed = Math.Min(car.Speed + 0.1, 3);
                }

                // 3. Оновлюємо позицію
                car.UpdatePosition(Player.Speed);

                // 4. Обгони
                if (car.PositionY < Player.PositionY && !overtakeLock)
                {
                    OvertakeCount += Player.Speed;
                    overtakeLock = true;
                }

                if (car.PositionX == Player.PositionX && !bumperOvertakeLock)
                {
                    OvertakeCount += 10 + Player.Speed;
                    bumperOvertakeLock = true;
                }

                // 5. Респавн
                if (car.PositionY > 1000)
                {
                    TryRespawnTrafficCarFromPool(car);
                    overtakeLock = false;
                    bumperOvertakeLock = false;
                }
            }
        }

        private void UpdateTraffic2()
        {
            // Групуємо машини по lane (позиція X), сортуємо по PositionY (від найвищого до найнижчого)
            var laneGroups = Traffic2
                .GroupBy(c => c.PositionX)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(c => c.PositionY).ToList()
                );

            foreach (var lane in laneGroups)
            {
                var carsInLane = lane.Value;

                for (int i = 0; i < carsInLane.Count; i++)
                {
                    var car = carsInLane[i];
                    Car? carAhead = (i > 0) ? carsInLane[i - 1] : null;

                    if (carAhead != null)
                    {
                        double gap = car.PositionY - carAhead.PositionY;

                        if (gap < MinGap)
                        {
                            car.Speed = Math.Min(car.Speed, carAhead.Speed);
                        }
                        else
                        {
                            car.Speed = Math.Min(car.Speed + 0.1, 3);
                        }
                    }

                    car.UpdatePosition(Player2.Speed);

                    if (car.PositionY < Player2.PositionY && !overtakeLock2)
                    {
                        OvertakeCount2 += Player2.Speed;
                        overtakeLock2 = true;
                    }

                    if (car.PositionX == Player2.PositionX && !bumperOvertakeLock2)
                    {
                        OvertakeCount2 += 10 + Player2.Speed;
                        bumperOvertakeLock2 = true;
                    }

                    if (car.PositionY > 1000)
                    {
                        TryRespawnTrafficCarFromPool2(car);
                        overtakeLock2 = false;
                        bumperOvertakeLock2 = false;
                    }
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
        private void TryRespawnTrafficCarFromPool2(TrafficCar car)
        {
            int maxAttempts = 10;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                double newX = _lanePositions[_random.Next(_lanePositions.Count)];
                double newY = -_random.Next(500, 1200);

                car.PositionX = newX;
                car.PositionY = newY;

                var bounds = car.GetBounds();
                bool overlaps = Traffic2.Any(other =>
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
        private void CheckCollisions2()
        {
            var playerBounds2 = Player2.GetBounds();

            foreach (var car in Traffic2)
            {
                if (playerBounds2.IntersectsWith(car.GetBounds()))
                {
                    OnCollision2();
                    Debug.WriteLine("COLLISION DETECTED!");

                    return;
                }
            }

            if (Player2.PositionX < RoadLeftBoundary || Player2.PositionX + Player2.Width > RoadRightBoundary)
            {
                OnCollision2();
                Debug.WriteLine("COLLISION DETECTED!");

            }
        }
        private bool _usedSecondLife = false;
        private double _invincibilityTime = 0;
        private const double InvincibilityDuration = 3.0;
        private double _blinkTimer = 0;
        private const double BlinkInterval = 0.2;
        private bool _isVisible = true;
        private string _originalImageSource; // Зберігає оригінальну текстуру
        private bool _usedSecondLife2 = false;
        private double _invincibilityTime2 = 0;
        private const double InvincibilityDuration2 = 3.0;
        private double _blinkTimer2 = 0;
        private const double BlinkInterval2 = 0.2;
        private bool _isVisible2 = true;
        private string _originalImageSource2; // Зберігає оригінальну текстуру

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
            if(IsGameOver && IsGameOver2 || selectedGameMode==GameMode.SinglePlayer) IsBothGameOver = true;
            CompositionTarget.Rendering -= GameLoop;
        }
        private void OnCollision2()
        {
            if (Player2.IsInvincible)
                return;

            if (Player2.HasSecondLife && !_usedSecondLife2)
            {
                ActivateSecondLife2();
                return;
            }

            CalculateReward2();

            int finalReward2 = EarnedMoney2;
            IsNewRecord2 = false;

            var currentPlayer2 = GameSession.Instance.CurrentPlayer2;
            if (currentPlayer2 == null) return;

            var bestScore2 = _db.ScoreEntries
                .Where(s => s.PlayerProfileId == currentPlayer2.PlayerProfileId && s.Difficulty == CurrentDifficulty)
                .OrderByDescending(s => s.Score)
                .Select(s => s.Score)
                .FirstOrDefault();

            if (OvertakeCount2 > bestScore2)
            {
                int bonus2 = (int)(EarnedMoney2 * 0.25);
                finalReward2 += bonus2;
                IsNewRecord2 = true;
                GameOverMessage2 = $"Зароблені гроші: {EarnedMoney2} + {bonus2} (новий рекорд!)";
            }
            else
            {
                GameOverMessage2 = $"Зароблені гроші: {EarnedMoney2}";
            }

            currentPlayer2.Money += finalReward2;
            CurrentMoney2 = currentPlayer2.Money;

            SavePlayerProfile2();
            SaveScore2(OvertakeCount2, CurrentDifficulty);
            EarnedMoney2 = finalReward2;

            IsGameOver2 = true;
            if (IsGameOver && IsGameOver2) IsBothGameOver2 = true;
            CompositionTarget.Rendering -= GameLoop2;
        }

        private void ActivateSecondLife()
        {
            _usedSecondLife = true;
            Player.IsInvincible = true;
            _invincibilityTime = InvincibilityDuration;
            _blinkTimer = 0;
            _isVisible = true;

            _originalImageSource = Player.ImageSource;
        }
        private void ActivateSecondLife2()
        {
            _usedSecondLife2 = true;
            Player2.IsInvincible = true;
            _invincibilityTime2 = InvincibilityDuration2;
            _blinkTimer2 = 0;
            _isVisible2 = true;

            _originalImageSource2 = Player2.ImageSource;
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
        private void HandleInvincibility2(double deltaTime)
        {
            if (!Player2.IsInvincible)
                return;

            _invincibilityTime2 -= deltaTime;
            _blinkTimer2 += deltaTime;

            if (_blinkTimer2 >= BlinkInterval2)
            {
                _isVisible2 = !_isVisible2;
                Player2.ImageSource = _isVisible2 ? _originalImageSource2 : null;
                _blinkTimer2 = 0;
            }

            if (_invincibilityTime2 <= 0)
            {
                Player2.IsInvincible = false;
                Player2.ImageSource = _originalImageSource2;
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
        private void SavePlayerProfile2()
        {
            using (var context = new GameDbContext())
            {
                var player2 = context.PlayerProfiles.FirstOrDefault(p => p.PlayerProfileId == GameSession.Instance.CurrentPlayer2.PlayerProfileId);
                if (player2 != null)
                {
                    player2.Money = GameSession.Instance.CurrentPlayer2.Money;
                    player2.SelectedCarId = GameSession.Instance.CurrentPlayer2.SelectedCarId;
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
        private void SaveScore2(double score, Difficulty difficulty)
        {
            var currentPlayer2 = GameSession.Instance.CurrentPlayer2;
            if (currentPlayer2 == null) return;

            var scoreEntry2 = new ScoreEntry
            {
                PlayerProfileId = currentPlayer2.PlayerProfileId,   // встановлюємо зв'язок з гравцем
                Score = score,
                Difficulty = difficulty,
                DateAchieved = DateTime.Now
            };

            _db.ScoreEntries.Add(scoreEntry2);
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
        private void UpdateFps2(double frameTime)
        {
            _frameCount2++;
            _totalFrameTime2 += frameTime;

            if (_totalFrameTime2 >= 1.0)
            {
                AverageFps2 = _frameCount2 / _totalFrameTime2;
                _frameCount2 = 0;
                _totalFrameTime2 = 0;
            }
        }
        #endregion
    }
}
