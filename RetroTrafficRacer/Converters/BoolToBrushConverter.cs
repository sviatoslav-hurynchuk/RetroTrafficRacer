using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace RetroTrafficRacer.Converters
{
    public class BoolToBrushConverter : IValueConverter
    {
        public Brush SelectedBrush { get; set; } = new SolidColorBrush(Color.FromRgb(50, 205, 50)); // LimeGreen
        public Brush DefaultBrush { get; set; } = new SolidColorBrush(Color.FromRgb(34, 67, 120)); // Same as your menu buttons

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isSelected = value is bool b && b;
            return isSelected ? SelectedBrush : DefaultBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

}
