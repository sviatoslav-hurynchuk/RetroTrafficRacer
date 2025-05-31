using System;
using System.ComponentModel;
using System.Windows; // Rect — в базу не зберігаємо
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media.Animation;

namespace RetroTrafficRacer.Models
{
    public class Car : INotifyPropertyChanged
    {
        // Первинний ключ

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CarType { get; set; } = string.Empty;
        public string CarInfo { get; set; } = string.Empty;
        public int Price { get; set; }
        private bool _isOwned { get; set; }
        [NotMapped]
        public bool IsOwned
        {
            get => _isOwned;
            set
            {
                if (_isOwned != value)
                {
                    _isOwned = value;
                    OnPropertyChanged(nameof(IsOwned));
                }
            }
        }
       

        private bool _isSelected;
        [NotMapped]
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged(nameof(IsSelected));
                }
            }
        }
        private string imageSource = string.Empty;
        public string ImageSource
        {
            get => imageSource;
            set
            {
                if (imageSource != value)
                {
                    imageSource = value;
                    OnPropertyChanged(nameof(ImageSource));
                }
            }
        }

        // Основні властивості машини
        private double width;
        [NotMapped]
        public double Width
        {
            get => width;
            set
            {
                if (width != value)
                {
                    width = value;
                    OnPropertyChanged(nameof(Width));
                }
            }
        }

        private double height;
        [NotMapped]
        public double Height
        {
            get => height;
            set
            {
                if (height != value)
                {
                    height = value;
                    OnPropertyChanged(nameof(Height));
                }
            }
        }

        private double speed;
        [NotMapped] 
        public double Speed
        {
            get => speed;
            set
            {
                if (speed != value)
                {
                    speed = value;
                    OnPropertyChanged(nameof(Speed));
                }
            }
        }
        private double speedInKm;
        [NotMapped]
        public double SpeedInKm 
        {
            get => speedInKm;
            set
            {
                if (speedInKm != value)
                {
                    speedInKm = value;
                    OnPropertyChanged(nameof(SpeedInKm));
                }
            }
        }
        private double turnSpeed;
        [NotMapped]
        public double TurnSpeed
        {
            get => turnSpeed;
            set
            {
                if (turnSpeed != value)
                {
                    turnSpeed = value;
                    OnPropertyChanged(nameof(TurnSpeed));
                }
            }
        }
        // Властивості позиції зазвичай НЕ зберігають у базі,
        // але якщо потрібно — можна.
        private double positionX;
        [NotMapped]
        public double PositionX
        {
            get => positionX;
            set
            {
                if (positionX != value)
                {
                    positionX = value;
                    OnPropertyChanged(nameof(PositionX));
                }
            }
        }

        private double positionY;
        [NotMapped]
        public double PositionY
        {
            get => positionY;
            set
            {
                if (positionY != value)
                {
                    positionY = value;
                    OnPropertyChanged(nameof(PositionY));
                }
            }
        }

        
        public Rect GetBounds()
        {
            return new Rect(PositionX, PositionY, Width - 15, Height - 15);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
