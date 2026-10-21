namespace MultiClod.App.Costs;

/// <summary>
/// Resolves which monthly subscription period "today" falls in, given the user's chosen
/// day-of-month (1-31). Pure so it's trivially testable and independent of the system clock.
/// </summary>
internal static class SubscriptionPeriod
{
    // The most recent occurrence of `day` on or before `today`. A month shorter than `day` uses its
    // last day instead (day 31 in February -> Feb 28/29).
    public static DateOnly StartFor(DateOnly today, int day)
    {
        day = Math.Clamp(day, 1, 31);

        var thisMonth = Occurrence(today.Year, today.Month, day);
        if (thisMonth <= today)
        {
            return thisMonth;
        }

        var previous = today.AddMonths(-1);
        return Occurrence(previous.Year, previous.Month, day);
    }

    private static DateOnly Occurrence(int year, int month, int day) =>
        new(year, month, Math.Min(day, DateTime.DaysInMonth(year, month)));
}
