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
        private readonly Stopwatch _stopwatch = new Stopwatch();
        private int _frameCount = 0;
        private double _totalFrameTime = 0;
        private double _averageFps;

        public double AverageFps
        {
            get => _averageFps;
            set => SetProperty(ref _averageFps, value);
        }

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

                    if (car.PositionY > 600)
                    {
                        car.ResetPosition();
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
    }
}
