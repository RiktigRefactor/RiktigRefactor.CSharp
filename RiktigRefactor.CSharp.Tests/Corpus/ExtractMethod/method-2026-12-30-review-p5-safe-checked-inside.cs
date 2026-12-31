// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var x = 1;
        /*[a*/
        ref int r = ref checked(x);
        r = 5;
        /*]a*/
        Console.WriteLine(x);
    }
}
