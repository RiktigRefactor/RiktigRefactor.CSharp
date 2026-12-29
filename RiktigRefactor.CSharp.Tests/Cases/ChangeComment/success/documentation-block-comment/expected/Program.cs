using System;

class Program
{
    static void Main()
    {
        if (Twice(4) != 8) throw new Exception();
    }

    /** <summary>Doubles the count.</summary> */
    static int Twice(int count) => count * 2;
}
