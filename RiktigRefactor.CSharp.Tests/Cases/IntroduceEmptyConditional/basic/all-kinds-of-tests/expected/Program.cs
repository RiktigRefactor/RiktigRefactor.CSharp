class Program
{
    static int Count(bool isNew, long count, string kind, System.DayOfWeek day, int? limit)
    {
        if (!isNew && (count == 1 || count != -2) && (kind == "a" || day == System.DayOfWeek.Monday) && limit != 5 && limit is not null)
        {
        }
        else
        {
        }
        return isNew ? 1 : 2;
    }

    static void Main()
    {
        Check(Count(true, 1, "a", default, null), 1);
        Check(Count(false, 1, "a", default, 7), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
