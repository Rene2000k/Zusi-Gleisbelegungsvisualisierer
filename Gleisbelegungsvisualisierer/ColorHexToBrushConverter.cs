using System;
using System.Globalization;
using System.Windows.Data;

namespace Gleisbelegungsvisualisierer
{
    public class ColorHexToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => Model.TrainColorPalette.ParseBrush(value as string);

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
