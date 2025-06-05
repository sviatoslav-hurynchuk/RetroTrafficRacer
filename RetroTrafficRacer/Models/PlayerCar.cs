using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RetroTrafficRacer.Models
{
    public class PlayerCar : Car, INotifyPropertyChanged
    {
        private bool _isInvincible;
        public bool IsInvincible
        {
            get => _isInvincible;
            set
            {
                if (_isInvincible != value)
                {
                    _isInvincible = value;
                    OnPropertyChanged(nameof(IsInvincible));
                }
            }
        }
        private bool _isVisible = true;


       

        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible != value)
                {
                    _isVisible = value;
                    OnPropertyChanged(nameof(IsVisible));
                }
            }
        }

        public PlayerCar()
        {
           
        }

        public void ToggleVisibility()
        {
            IsVisible = !IsVisible;
        }

        public void Accelerate(double amount)
        {
            Speed = Math.Min(Speed + amount, MaxSpeed);
            OnPropertyChanged(nameof(Speed));
        }

        public void Decelerate(double amount)
        {
            Speed = Math.Max(Speed - amount, 0);
            OnPropertyChanged(nameof(Speed));
        }

       

        public void UpdatePosition(double playerSpeed)
        {
            PositionY -= (Speed - playerSpeed);
            OnPropertyChanged(nameof(PositionY));
        }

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
