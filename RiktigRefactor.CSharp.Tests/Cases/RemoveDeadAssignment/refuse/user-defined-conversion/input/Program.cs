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
        Loud scratch = null;
        /*|*/scratch = 5;
        if (Loud.Conversions != 1)
        {
            throw new Exception("conversions " + Loud.Conversions);
        }
    }
}
