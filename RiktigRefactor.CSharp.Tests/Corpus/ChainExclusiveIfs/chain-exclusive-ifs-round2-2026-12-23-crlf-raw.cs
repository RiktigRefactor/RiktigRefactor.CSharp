// ATTACK a -
using System;
class P
{
    static void T(string v)
    {
        /*@a*/if (v == "a\r\nb") { Console.WriteLine("first"); }
        if (v == """
            a
            b
            """) { Console.WriteLine("second"); }
    }
    static void Main() { T("a\r\nb"); T("a\nb"); }
}
