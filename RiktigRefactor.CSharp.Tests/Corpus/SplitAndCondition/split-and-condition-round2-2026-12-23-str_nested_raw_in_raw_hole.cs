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
        /*@a*/if (A() && B())
        {
            Show($"""
                a{"""
                    in
                      ner
                    """}
                b
                """);
        }
    }
}
