using System;

struct Celsius
{
    public double Degrees;

    public static implicit operator Kelvin(Celsius celsius)
    {
        Program.Log += "convert ";
        return new Kelvin { Degrees = celsius.Degrees + 273.15 };
    }
}

struct Kelvin
{
    public double Degrees;
}

class Program
{
    public static string Log = "";

    static Celsius Read()
    {
        Log += "read ";
        return new Celsius { Degrees = 20 };
    }

    static int Count()
    {
        Log += "count ";
        return 1;
    }

    static void Main()
    {
        (Kelvin, int)? reading = /*[*/(Read(), Count())/*]*/;
        Console.WriteLine(Log + reading!.Value.Item1.Degrees);
        if (Log != "read convert count ")
            throw new Exception("the element was converted at another time: " + Log);
    }
}
