using Xceed.Wpf.Toolkit;

namespace SMT.Helpers;

/// <summary>
/// Number field that reads both "." and "," as the decimal separator, whatever the system uses.
/// The zoom thresholds end at 10, so neither can be a thousands separator.
/// </summary>
public class ZoomThresholdUpDown : DecimalUpDown
{
    protected override decimal? ConvertTextToValue(string text)
    {
        string separator = CultureInfo.NumberFormat.NumberDecimalSeparator;
        return base.ConvertTextToValue(text?.Replace(".", separator).Replace(",", separator));
    }
}
