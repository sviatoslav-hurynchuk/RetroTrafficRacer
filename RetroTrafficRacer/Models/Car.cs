using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Car : INotifyPropertyChanged
{
    private int positionX;
    public int PositionX
    {
        get => positionX;
        set
        {
            if (positionX != value)
            {
                positionX = value;
                OnPropertyChanged(nameof(PositionX));
            }
        }
    }

    private int positionY;
    public int PositionY
    {
        get => positionY;
        set
        {
            if (positionY != value)
            {
                positionY = value;
                OnPropertyChanged(nameof(PositionY));
            }
        }
    }

    private int speed;
    public int Speed
    {
        get => speed;
        set
        {
            if (speed != value)
            {
                speed = value;
                OnPropertyChanged(nameof(Speed));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
