using Humanizer;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace PracticaFinanzas.Converters
{
    public class FechaAEstimacion : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            DateTime fecha = (DateTime)value;

            return fecha.Humanize(dateToCompareAgainst: DateTime.Now, culture: CultureInfo.GetCultureInfo("es-ES"));
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
