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

        public double MaxSpeed { get; set; } = 9;

        public void Accelerate(double amount)
        {
            Speed = Math.Min(Speed + amount, MaxSpeed);
        }

        public void Decelerate(double amount)
        {
            Speed = Math.Max(Speed - amount, 0);
        }

        public PlayerCar(){ }
        public void MoveLeft()
    {
        PositionX -= TurnSpeed;
        OnPropertyChanged(nameof(PositionX));
    }

    public void MoveRight()
    {
        PositionX += TurnSpeed;
        OnPropertyChanged(nameof(PositionX)); 
    }
    }

}



