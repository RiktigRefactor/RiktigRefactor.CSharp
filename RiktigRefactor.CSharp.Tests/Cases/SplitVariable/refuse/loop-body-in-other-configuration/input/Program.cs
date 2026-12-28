using System;

class Program
{
#if OTHER
    static void Main() => Repeat(false, 1);
    static void Repeat(bool again, int number) { while (again) /*
#endif
#if !OTHER
    static readonly int One = 1;

    static void Main()
    {
        var number = One;
        Check(number, 1);
        /* */
        /*|*/number = 2;
        Check(number, 2);
    }
#endif

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
