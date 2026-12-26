using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static readonly DayOfWeek[] Names = new[] { DayOfWeek.Saturday, DayOfWeek.Sunday };
    static bool IsWeekend(DayOfWeek day) => Names.Contains(day);

    static void Main() => Check(IsWeekend(DayOfWeek.Sunday), true);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
