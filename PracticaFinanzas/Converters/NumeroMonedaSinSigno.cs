using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace PracticaFinanzas.Converters
{
    public class NumeroMonedaSinSigno : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var entrada = (float)value;
            return $"{Math.Abs(Math.Round(entrada, 2)):F2}€";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
