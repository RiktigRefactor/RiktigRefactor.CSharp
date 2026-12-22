using System;
using System.Collections.Generic;

namespace System.Runtime.CompilerServices
{
    static class FormattableStringFactory
    {
        public static FormattableString Create(string format, params object[] arguments)
        {
            Program.Trace.Add("Order initialized");
            return null!;
        }
    }
}

static class Order
{
    public static FormattableString Text = $"abc";

    public static int /*|*/Count = 7;
}

static class Pricing
{
}

static class Program
{
    public static List<string> Trace = new();

    static void Main()
    {
        Trace.Add("count " + Order.Count);
        GC.KeepAlive(Order.Text);
        if (string.Join("|", Trace) != "Order initialized|count 7")
            throw new Exception("initialization order changed: " + string.Join("|", Trace));
    }
}
