using System;

class Program
{
    public static int /*|*/Count = 1;

    static void Main()
    {
        var name = nameof(Count);
        if (typeof(Program).GetField(name) is null)
        {
            throw new Exception("Reflection finds the field by the name that the variable keeps.");
        }
    }
}

class Target
{
}
