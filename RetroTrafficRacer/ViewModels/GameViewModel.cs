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
    public class GameViewModel : INotifyPropertyChanged
    {
        private readonly Stopwatch _stopwatch = new Stopwatch();

        public PlayerCar Player { get; set; } = new PlayerCar { PositionX = 200, PositionY = 400 };
        public ObservableCollection<TrafficCar> Traffic { get; set; } = new ObservableCollection<TrafficCar>();

        public ICommand MoveLeftCommand { get; }
        public ICommand MoveRightCommand { get; }

      

        public GameViewModel()
        {
            MoveLeftCommand = new RelayCommand(Player.MoveLeft);
            MoveRightCommand = new RelayCommand(Player.MoveRight);

            Traffic.Add(new TrafficCar { PositionX = 100, PositionY = -150, Speed = 3 });
            Traffic.Add(new TrafficCar { PositionX = 250, PositionY = -300, Speed = 4 });
            _stopwatch.Start();

            // Плавна анімація
            System.Windows.Media.CompositionTarget.Rendering += GameLoop;
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            _stopwatch.Stop(); // Зупиняємо, щоб дізнатися час попереднього кадру
            var frameTime = _stopwatch.ElapsedMilliseconds;
            Debug.WriteLine($"Frame time: {frameTime} ms");
            _stopwatch.Restart(); // Перезапускаємо для наступного кадру

          
                foreach (var car in Traffic)
                {
                    car.MoveDown();

                    if (car.PositionY > 600)
                    {
                        car.ResetPosition();
                    }
                }
            
        }

      

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
