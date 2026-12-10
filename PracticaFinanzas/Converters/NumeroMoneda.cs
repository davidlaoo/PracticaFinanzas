using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace PracticaFinanzas.Converters
{
    public class NumeroMoneda : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var entrada = (float)value;
            var signo = entrada > 0 ? "+ " : "- ";
            signo = entrada == 0 ? "" : signo; // caso cero

            return $"{signo}{Math.Abs(Math.Round(entrada, 2))}€";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
