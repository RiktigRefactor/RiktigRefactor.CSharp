using System;

class Program
{
    static void Main()
    {
        if (Sum(1 /* one */, 2) != 3) throw new Exception();
    }

    static int Sum(int first, int second) => first + second;
}
