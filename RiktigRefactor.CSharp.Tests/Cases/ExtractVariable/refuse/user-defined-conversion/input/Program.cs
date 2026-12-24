using System;

class Program
{
    static int Three() => 3;

    record Meters(int Value)
    {
        public static implicit operator Meters(int value) => new(value);
    }

    static void Main()
    {
        Meters length = /*[*/Three()/*]*/;
        if (length.Value != 3)
        {
            throw new Exception("Expected 3.");
        }
    }
}
