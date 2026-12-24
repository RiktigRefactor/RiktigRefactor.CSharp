// ATTACK a -
using System;
class P
{
    static void M(int i) { Console.WriteLine("int " + i); }
    static void M(string s) { Console.WriteLine("string " + s); }
    static void Run(bool c)
    {
        dynamic d = c ? 1 : "s";
        if (c)
        {
            M(new object());
            void M(object o) { Console.WriteLine("local " + o.GetType().Name); }
        }
        else
        {
            Console.WriteLine("else");
        }
        /*@a*/M(d);
    }
    static void Main() { Run(true); Run(false); }
}
