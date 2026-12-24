// ATTACK a -
// ATTACK b -
using System;
using System.Runtime.CompilerServices;
class P
{
    static void Check(bool v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("[" + e + "]");
    static void Main()
    {
        int a = 1, b = 2;
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@a*/Check(  a	<   b   /* c */ ||  a==b );
            if (a > 0)
            {
                    Console.WriteLine("pos");
            }
            else
            {
          Console.WriteLine("neg");
            }
            /*@b*/Check(a < /* one
            two */ b);
    }
}
