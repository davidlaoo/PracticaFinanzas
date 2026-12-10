using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace PracticaFinanzas.Converters
{
    public class NumeroColor : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var entrada = (float)value;
            Color color = entrada > 0 ? Colors.Green : Colors.Red;

            return color;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
