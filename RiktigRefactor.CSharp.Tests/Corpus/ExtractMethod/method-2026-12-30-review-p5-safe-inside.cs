// ATTACK a Extracted
using System;
class Program
{
    static void Main()
    {
        var x = 1;
        /*[a*/
        ref int r = ref x!;
        r = 5;
        Console.WriteLine(x);
        /*]a*/
        Console.WriteLine(x);
    }
}
