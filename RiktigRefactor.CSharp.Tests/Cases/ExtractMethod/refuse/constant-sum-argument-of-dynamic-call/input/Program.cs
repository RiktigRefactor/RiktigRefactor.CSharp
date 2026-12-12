using System;

class Meter
{
    public string Set(byte level) => "level " + level;
}

class Program
{
    static void Main()
    {
        dynamic meter = new Meter();
        Console.WriteLine(meter.Set(/*[*/2 + 3/*]*/));
    }
}
