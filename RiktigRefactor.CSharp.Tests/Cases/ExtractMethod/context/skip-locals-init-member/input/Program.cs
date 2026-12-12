using System.Runtime.CompilerServices;

class Program
{
    [SkipLocalsInit]
    static unsafe int Twice(int value)
    {
        return /*[*/value * 2/*]*/;
    }

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}
