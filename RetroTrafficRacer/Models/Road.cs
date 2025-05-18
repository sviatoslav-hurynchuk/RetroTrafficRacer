using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;


namespace RetroTrafficRacer.Models
{
    public class Road : INotifyPropertyChanged
    {
        private double _road1Y = 0;
        private double _road2Y = -600;

        public Road()
        {
            switch (GameSettings.Instance.CurrentDifficulty)
            {
                case Difficulty.Easy:
                   Speed = 4;
                    break;
                case Difficulty.Medium:
                    Speed = 6;
                    break;
                case Difficulty.Hard:
                    Speed = 8;
                    break;
            }
        }
        
        public double Road1Y
        {
            get => _road1Y;
            private set
            {
                if (_road1Y != value)
                {
                    _road1Y = value;
                    OnPropertyChanged(nameof(Road1Y));
                }
            }
        }

        public double Road2Y
        {
            get => _road2Y;
            private set
            {
                if (_road2Y != value)
                {
                    _road2Y = value;
                    OnPropertyChanged(nameof(Road2Y));
                }
            }
        }

        private double _speed;
        public double Speed
        {
            get => _speed;
            set
            {
                if (_speed != value)
                {
                    _speed = value;
                    OnPropertyChanged(nameof(Speed));
                }
            }
        }

        public void Update()
        {
            Road1Y += Speed;
            Road2Y += Speed;

            if (Road1Y >= 600) Road1Y = -600;
            if (Road2Y >= 600) Road2Y = -600;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
