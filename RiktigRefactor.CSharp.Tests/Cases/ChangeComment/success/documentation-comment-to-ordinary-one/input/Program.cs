using System;

class Program
{
    static void Main()
    {
        if (Twice(4) != 8) throw new Exception();
    }

    /// <summary>Twice the count.</summary>
    /// <param name="count">Any number.</param>
    static int Twice(int count) => count * 2;
}
