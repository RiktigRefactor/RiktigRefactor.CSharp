// ATTACK a -
using System;
class P
{
    static void Main()
    {
        var count = 1;
        /*@a*/if (count > 0)
        {
            if (count < 9)
            {
                Console.WriteLine(count);
            }
        }
    }
}
//// FILE Other.cs
class Q { }
