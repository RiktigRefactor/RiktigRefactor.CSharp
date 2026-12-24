using System;

class Program
{
    static string log = "";

    static T Trace<T>(string text, T value)
    {
        log += text;
        return value;
    }

    struct Meters
    {
        public int Value;

        public static implicit operator Meters(int value) => new() { Value = Trace("c", value) };
    }

    static void Main()
    {
        var five = 5;
        var /*|*/value = Trace("a", 1);
        (Meters, int) pair = (five, value);
        if (log != "ac" || pair.Item2 != 1)
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}
