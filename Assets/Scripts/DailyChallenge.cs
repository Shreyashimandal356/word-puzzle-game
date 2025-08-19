using System;
public static class DailyChallenge
{
    public static int TodaySeedUtc()
    {
        var d = DateTime.UtcNow.Date;
        return d.Year * 10000 + d.Month * 100 + d.Day;
    }
}
