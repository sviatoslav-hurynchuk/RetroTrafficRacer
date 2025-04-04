using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetroTrafficRacer.Models
{
    public class TrafficCar : Car
    {
        private Random _random = new Random();
        public void MoveDown() => PositionY += Speed;

        public void ResetPosition()
        {
            PositionY = -100;
            PositionX = _random.Next(50, 350);
        }
    }

}
