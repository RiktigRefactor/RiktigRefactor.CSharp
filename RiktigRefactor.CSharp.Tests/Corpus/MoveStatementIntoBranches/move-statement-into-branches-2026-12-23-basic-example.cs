// ATTACK a -
using System;
class P
{
    static void Main()
    {
        var count = 1;
        if (count > 0)
        {
            count += 1;
        }
        else
        {
            count -= 1;
        }
        /*@a*/Console.WriteLine(count);
    }
}
//// FILE Other.cs
class Q { }
