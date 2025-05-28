using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetroTrafficRacer.Models
{
    public class PlayerCar : Car
    {
        

        public PlayerCar()
        {
           //ImageSource = "../Assets/Countach.png"; 
        }
        public void MoveLeft()
    {
        PositionX -= Speed;
        OnPropertyChanged(nameof(PositionX));
    }

    public void MoveRight()
    {
        PositionX += Speed;
        OnPropertyChanged(nameof(PositionX)); 
    }
    }

}



