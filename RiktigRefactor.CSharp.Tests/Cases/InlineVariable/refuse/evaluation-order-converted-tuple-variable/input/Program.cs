using System;

class Celsius { public double Degrees; }

class Fahrenheit
{
    public double Degrees;
    public static int Conversions;
    public static implicit operator Fahrenheit(Celsius c) { Conversions++; return new Fahrenheit { Degrees = c.Degrees * 9 / 5 + 32 }; }
}

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static int ConversionsSoFar() => Fahrenheit.Conversions;

    static void Report((Fahrenheit Temperature, string Place) reading, int conversionsBefore)
        => Expect("kettle: 212 F, conversions before this one: 0", $"{reading.Place}: {reading.Temperature.Degrees} F, conversions before this one: {conversionsBefore}");

    static void Main()
    {
        (Celsius, string) reading = (new Celsius { Degrees = 100 }, "kettle");
        var /*|*/before = ConversionsSoFar();
        Report(reading, before);
    }
}
