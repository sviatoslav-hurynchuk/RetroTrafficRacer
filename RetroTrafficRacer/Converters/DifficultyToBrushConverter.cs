using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using RetroTrafficRacer.Models;

namespace RetroTrafficRacer.Converters
{
    public class DifficultyToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Difficulty difficulty)
            {
                return difficulty switch
                {
                    Difficulty.Easy => Brushes.LightGreen,
                    Difficulty.Medium => Brushes.Orange,
                    Difficulty.Hard => Brushes.Red,
                    _ => Brushes.Gray
                };
            }

            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
