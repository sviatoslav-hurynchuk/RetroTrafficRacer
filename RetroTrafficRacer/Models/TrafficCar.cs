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
      

        private static readonly Random _random = new Random();
        public double RotationAngle { get; set; } = 0; 

        public TrafficCar(){ }
        public void UpdatePosition(double playerSpeed)
        {
            PositionY -= (Speed - playerSpeed);
        }

    }

}
