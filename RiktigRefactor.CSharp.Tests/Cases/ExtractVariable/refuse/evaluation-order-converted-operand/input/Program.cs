using System;

class Program
{
    static string log = "";

    static T Trace<T>(string text, T value)
    {
        log += text;
        return value;
    }

    class Meters
    {
        public int Value;

        public static implicit operator Meters(int value) => new() { Value = Trace("c", value) };

        public static Meters operator +(Meters left, Meters right) => right;
    }

    static void Main()
    {
        var five = 5;
        Meters limit;
        limit = five + /*[*/Trace("a", new Meters())/*]*/;
        if (log != "ca" || limit.Value != 0)
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}
