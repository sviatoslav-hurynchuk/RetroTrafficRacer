using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RetroTrafficRacer.Models
{
    public class TrafficCar : Car, INotifyPropertyChanged
    {
        private double _rotationAngle = 0;



        public double RotationAngle
        {
            get => _rotationAngle;
            set
            {
                if (_rotationAngle != value)
                {
                    _rotationAngle = value;
                    OnPropertyChanged(nameof(RotationAngle));
                }
            }
        }

     

        public TrafficCar() { }

        public void UpdatePosition(double playerSpeed)
        {
            PositionY -= (Speed - playerSpeed);
        }

       

      
    }
}
