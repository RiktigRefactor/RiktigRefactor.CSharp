// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var x = 1;
        ref int r = ref x!;
        /*[a*/
        Console.WriteLine(x);
        /*]a*/
        r = 5;
        Console.WriteLine(x);
    }
}
