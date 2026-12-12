using System.Reflection;

class Program
{
    static int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        var scale = typeof(Program).GetMethod("Scale", BindingFlags.NonPublic | BindingFlags.Static);
        if (Twice(4) != 8 || scale is not null)
        {
            throw new System.Exception("The result should be 8, and Program should have no method named Scale.");
        }
    }
}
