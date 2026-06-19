using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AlcaldiaColon.Converters;

/// <summary>Muestra/oculta un panel según el paso actual.</summary>
public class StepVisibilityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int step && parameter is string p && int.TryParse(p, out int target))
            return step == target;
        return false;
    }
    public object? ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}

/// <summary>Cambia el color del borde/fondo de tarjetas de tipo según IsSelected.</summary>
public class BoolToColorConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        bool isSelected = values.Count > 0 && values[0] is true;
        string mode = values.Count > 1 && values[1] is string s ? s : "border";

        if (mode == "bg")
            return isSelected
                ? new SolidColorBrush(Color.Parse("#EDE7F6"))
                : new SolidColorBrush(Colors.White);

        // border mode
        return isSelected
            ? new SolidColorBrush(Color.Parse("#6B3FA0"))
            : new SolidColorBrush(Color.Parse("#E5E7EB"));
    }
}

/// <summary>Devuelve colores según el nivel de severidad del slider (1-5).</summary>
public class SeverityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        double sev = value is double d ? d : 3;
        string mode = parameter as string ?? "bg";

        var (bg, text) = sev switch
        {
            <= 1 => ("#E8F5E9", "#2E7D32"),
            <= 2 => ("#F3E5F5", "#6A1B9A"),
            <= 3 => ("#FFF8E1", "#E65100"),
            <= 4 => ("#FBE9E7", "#BF360C"),
            _    => ("#FFEBEE", "#B71C1C"),
        };

        var barActive = sev switch
        {
            <= 1 => "#4CAF50",
            <= 2 => "#AB47BC",
            <= 3 => "#FF9800",
            <= 4 => "#F4511E",
            _    => "#F44336",
        };
        const string barInactive = "#E5E7EB";

        return mode switch
        {
            "text" => new SolidColorBrush(Color.Parse(text)),
            "bar2" => new SolidColorBrush(Color.Parse(sev >= 2 ? barActive : barInactive)),
            "bar3" => new SolidColorBrush(Color.Parse(sev >= 3 ? barActive : barInactive)),
            "bar4" => new SolidColorBrush(Color.Parse(sev >= 4 ? barActive : barInactive)),
            "bar5" => new SolidColorBrush(Color.Parse(sev >= 5 ? barActive : barInactive)),
            _      => new SolidColorBrush(Color.Parse(bg)),   // "bg" default
        };
    }

    public object? ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}

/// <summary>Compara un valor con el parámetro y devuelve bool.</summary>
public class EqualityConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value?.ToString() == parameter?.ToString();
    public object? ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotImplementedException();
}
