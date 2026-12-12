using System.Reflection;

class Calculator
{
    public static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }
}

class Ruler
{
    public static int Scale => 1;
}

class Program
{
    static void Main()
    {
        var scale = typeof(Calculator).GetMethod(nameof(Ruler.Scale), BindingFlags.NonPublic | BindingFlags.Static);
        if (Calculator.Twice(4) != 8 || scale is not null)
        {
            throw new System.Exception("The result should be 8, and Calculator should have no method named Scale.");
        }
    }
}
