using System;
using System.ComponentModel;
using System.Windows; // Rect — в базу не зберігаємо
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace RetroTrafficRacer.Models
{
    public class Car : INotifyPropertyChanged
    {
        // Первинний ключ
       
            public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string CarType { get; set; } = string.Empty;
        public string CarInfo { get; set; } = "";
        public bool IsOwned { get; set; }

        public int Price { get; set; }  // 🔹 обов’язково
        private string imageSource;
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
            return new Rect(PositionX, PositionY, Width - 20, Height - 10);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
