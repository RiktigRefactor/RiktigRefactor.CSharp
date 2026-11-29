#define TRACE_TAX

using System.Diagnostics;

public static class Order
{
    public static int /*|*/Tax(int amount)
    {
        Log.Count();
        return amount / 4;
    }
}

public static class Log
{
    public static int Calls;

    [Conditional("TRACE_TAX")]
    public static void Count() => Calls++;
}
