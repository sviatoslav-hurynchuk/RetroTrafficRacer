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
        public bool IsInvincible { get; set; } = false;

        // для блимання
        public bool IsVisible { get; set; } = true;

        public void ToggleVisibility()
        {
            IsVisible = !IsVisible;
        }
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



