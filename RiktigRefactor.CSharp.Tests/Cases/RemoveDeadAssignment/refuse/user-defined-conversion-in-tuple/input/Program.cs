using System;

class Loud
{
    public static int Conversions;

    public static implicit operator Loud(int value)
    {
        Conversions++;
        return new Loud();
    }
}

class Program
{
    static void Main()
    {
        var numbers = (1, 2);
        (Loud, int) scratch = (null, 0);
        /*|*/scratch = numbers;
        if (Loud.Conversions != 1)
        {
            throw new Exception("conversions " + Loud.Conversions);
        }
    }
}
