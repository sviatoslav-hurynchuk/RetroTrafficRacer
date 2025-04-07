using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetroTrafficRacer.Models
{
    public class PlayerCar : Car
    {
        private int positionX;
        private int positionY;

        public int PositionX
        {
            get => positionX;
            set
            {
                positionX = value;
                Debug.WriteLine($"PositionX changed to {positionX}");
                OnPropertyChanged(nameof(PositionX));
            }
        }   

        public int PositionY
        {
            get => positionY;
            set
            {
                positionY = value;
                Debug.WriteLine($"PositionY changed to {positionY}");
                OnPropertyChanged(nameof(PositionY));
            }
        }


      

    public void MoveLeft()
    {
        PositionX -= 5;
        OnPropertyChanged(nameof(PositionX)); // Оновлення UI
    }

    public void MoveRight()
    {
        PositionX += 5;
        OnPropertyChanged(nameof(PositionX)); // Оновлення UI
    }
}

    }



