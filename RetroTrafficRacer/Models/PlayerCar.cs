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
    public void MoveLeft()
    {
        PositionX -= 1;
        OnPropertyChanged(nameof(PositionX));
    }

    public void MoveRight()
    {
        PositionX += 1;
        OnPropertyChanged(nameof(PositionX)); 
    }
}

    }



