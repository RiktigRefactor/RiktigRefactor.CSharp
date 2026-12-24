// ATTACK a -
using System;
using System.Text;

class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(object s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        int x = 5;
        /*@a*/if (A() && @"a
            b".Length > 2 && $@"c
            {x:0
            0}".Length > 2 && """
            r
             s
            """.Length > 1)
        {
            Show(@"a
            b".Length + $@"c
            {x:0
            0}" + """
            r
             s
            """);
        }
    }
}
