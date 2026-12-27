using System.Globalization;
using System.Windows.Data;

namespace FitLab.App.Controls;

/// <summary>Binds a group of radio buttons to one enum property. The parameter is the button's enum value.</summary>
public sealed class EnumMatchConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value.Equals(parameter);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is true ? parameter : Binding.DoNothing;
}
