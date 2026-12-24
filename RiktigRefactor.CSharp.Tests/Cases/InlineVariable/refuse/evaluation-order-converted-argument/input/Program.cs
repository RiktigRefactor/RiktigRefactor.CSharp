using System;

class Program
{
    static string log = "";

    static T Trace<T>(string text, T value)
    {
        log += text;
        return value;
    }

    static void Use(Meters length, int count)
    {
    }

    struct Meters
    {
        public int Value;

        public static implicit operator Meters(int value) => new() { Value = Trace("c", value) };
    }

    static void Main()
    {
        var /*|*/value = Trace("a", 1);
        Use(5, value);
        if (log != "ac")
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}
