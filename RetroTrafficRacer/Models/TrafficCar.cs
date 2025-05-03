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
        public readonly List<string> _trafficTextures = new List<string>
        {
            "../Assets/Chrysler.png",
            "../Assets/ChryslerConvertible.png",
                        "../Assets/Lincoln.png",
                        "../Assets/BrownCruiser.png",
                        "../Assets/YellowCruiser.png"

        };

        private static readonly Random _random = new Random();

        public TrafficCar()
        {
            int index = _random.Next(_trafficTextures.Count);
            ImageSource = _trafficTextures[index];
        }
        public void MoveDown() => PositionY += Speed;
       
    }

}
