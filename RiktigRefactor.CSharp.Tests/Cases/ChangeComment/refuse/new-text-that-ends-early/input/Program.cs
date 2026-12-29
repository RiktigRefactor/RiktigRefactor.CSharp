using System;

class Program
{
    static void Main()
    {
        if (Twice(/* the size */ 4) != 8) throw new Exception();
    }

    static int Twice(int count) => count * 2;
}
