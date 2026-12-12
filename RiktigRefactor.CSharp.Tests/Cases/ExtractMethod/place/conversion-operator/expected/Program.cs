class Meters
{
    public double Value;

    public static explicit operator Meters(double feet) => new Meters { Value = Extracted(feet) };

    private static double Extracted(double feet) => feet * 0.5;
}

class Program
{
    static void Main()
    {
        if (((Meters)4.0).Value != 2.0)
        {
            throw new System.Exception("The value should be 2.");
        }
    }
}
