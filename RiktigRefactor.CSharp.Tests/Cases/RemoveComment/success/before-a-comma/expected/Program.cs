using System;

class Program
{
    static void Main()
    {
        if (Sum(1, 2) != 3) throw new Exception();
    }

    static int Sum(int first, int second) => first + second;
}
