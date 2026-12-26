using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static bool IsWeekend(DayOfWeek day) => /*[*/new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }/*]*/.Contains(day);

    static void Main() => Check(IsWeekend(DayOfWeek.Sunday), true);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
