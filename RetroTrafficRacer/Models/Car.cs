using System;
using System.Collections.Generic;
using System.Windows;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Car : INotifyPropertyChanged
{
    private double width;
    public double Width
    {
        get => width;
        set
        {
            if (width != value)
            {
                width = value;
                OnPropertyChanged(nameof(Width));
            }
        }
    }

    private double height;
    public double Height
    {
        get => height;
        set
        {
            if (height != value)
            {
                height = value;
                OnPropertyChanged(nameof(Height));
            }
        }
    }


    private double positionX;
    public double PositionX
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

    private double positionY;
    public double PositionY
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

    private double speed;
    public double Speed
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

    private string _imageSource;

    public string ImageSource
    {
        get => _imageSource;
        set
        {
            _imageSource = value;
            OnPropertyChanged(nameof(ImageSource));
        }
    }

    public Rect GetBounds()
{
    return new Rect(PositionX, PositionY, Width-20, Height-10);
}

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
