using System;

class Program
{
    static void Main()
    {
        if (Twice(4) != 8) throw new Exception();
    }

    static int Twice(int count) => count * 2;
}
