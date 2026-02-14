using System.Globalization;

namespace Radsoft.DPLK.Front.Shared;

#region Numeric Format Method
public static class NumericFormatExtension
{
    public static string ToCurrencyFormat(this decimal? value, int? fractionalCustom = null, bool? forceUsingScale = null)
    {
        if (value.HasValue)
            return value.Value.ToCurrencyFormat(fractionalCustom, forceUsingScale);
        return string.Empty;
    }

    public static string ToCurrencyFormat(this decimal value, int? fractionalCustom = null, bool? forceUsingScale = null)
    {
        bool withScale = Math.Abs(value % 1) != 0.00M;
        int fractional = 0;
        if (withScale)
        {
            string valueString = Math.Abs(value % 1).ToString();
            if (valueString.Contains("."))
                fractional = Math.Abs(value % 1).ToString().Split('.')[1].Length;
            else
                fractional = Math.Abs(value % 1).ToString().Split(',')[1].Length;

            fractional = fractionalCustom ?? fractional;
        }

        if (forceUsingScale.HasValue && forceUsingScale.Value && fractionalCustom.HasValue)
            fractional = fractionalCustom.Value;

        return string.Format(CultureInfo.CreateSpecificCulture("en-us"), $"{{0:N{fractional}}}", value);
    }

    public static string ToCurrencyFormat(this double value, int? fractionalCustom = null)
    {
        bool withScale = Math.Abs(value % 1) != 0.00D;
        int fractional = 0;
        if (withScale)
        {
            string valueString = Math.Abs(value % 1).ToString();
            if (valueString.Contains("."))
                fractional = Math.Abs(value % 1).ToString().Split('.')[1].Length;
            else
                fractional = Math.Abs(value % 1).ToString().Split(',')[1].Length;

            fractional = fractionalCustom ?? fractional;
        }

        return string.Format(CultureInfo.CreateSpecificCulture("en-us"), $"{{0:N{fractional}}}", value);
    }

    public static string ToCurrencyFormat(this int value)
    {
        return string.Format(CultureInfo.CreateSpecificCulture("en-us"), "{0:N}", value);
    }

    public static string ToCurrencyFormat(this long value, bool withScale = false)
    {
        return string.Format(CultureInfo.CreateSpecificCulture("en-us"), "{0:N}", value);
    }

    public static decimal ToTruncate(this decimal value)
    {
        bool withScale = Math.Abs(value % 1) != 0.00M;
        if (withScale)
            return value;
        else
            return Math.Truncate(value);
    }

    public static decimal? ToTruncate(this decimal? value)
    {
        if (value.HasValue)
        {
            bool withScale = Math.Abs(value.Value % 1) != 0.00M;
            if (withScale)
                return value.Value;
            else
                return Math.Truncate(value.Value);
        }
        return value;
    }
}
#endregion

#region Date
public static class DateTimeExtensionMethod
{
    public static IEnumerable<DateTime> Range(this DateTime startDate, DateTime endDate)
    {
        return Enumerable.Range(0, (endDate - startDate).Days + 1).Select(d => startDate.AddDays(d));
    }

    public static DateOnly? ToDateOnly(this DateTime? date)
    {
        return (date.HasValue ? new DateOnly(date.Value.Year, date.Value.Month, date.Value.Day) : null);
    }

    public static DateOnly ToDateOnly(this DateTime date)
    {
        return new DateOnly(date.Year, date.Month, date.Day);
    }

    public static DateTime GetLastDay(this DateTime date)
    {
        var nextMonth = new DateTime(date.Year, date.Month, 1).AddMonths(1);
        return nextMonth.AddDays(-1);
    }
}

public static class DateOnlyExtensionMethod
{
    public static DateTime? ToDateTime(this DateOnly? date, TimeOnly time)
    {
        return (date.HasValue ? date.Value.ToDateTime(time) : null);
    }
}
#endregion