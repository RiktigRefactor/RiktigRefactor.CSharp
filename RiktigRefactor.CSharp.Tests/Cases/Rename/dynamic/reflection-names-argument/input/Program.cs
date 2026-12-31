using System;
using System.Reflection;

class Program
{
    public static int Subtract(int /*|*/left, int right) => left - right;

    static void Main()
    {
        var difference = typeof(Program).InvokeMember(
            "Subtract",
            BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.Public,
            null,
            null,
            new object[] { 2, 10 },
            null,
            null,
            new[] { "right", "left" });
        if (!8.Equals(difference))
        {
            throw new Exception("Reflection gives the arguments to the parameters by their names.");
        }
    }
}
