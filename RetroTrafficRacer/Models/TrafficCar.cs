using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace RetroTrafficRacer.Models
{
    public class TrafficCar : Car
    {
        private readonly Random _random = new Random();
        private readonly int _laneMin = 50;
        private readonly int _laneMax = 350;
        public void MoveDown() => PositionY += Speed;

        public void ResetPosition()
        {
            PositionY = -100;
            PositionX = _random.Next(_laneMin, _laneMax);
            OnPropertyChanged(nameof(PositionX));
            OnPropertyChanged(nameof(PositionY));
        }
    }

}
