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
       
        

        public void MoveDown() => PositionY += Speed;
       
    }

}
