// ATTACK a not
// ATTACK b var
// ATTACK c _
// ATTACK d or
// ATTACK e and
using System;
class /*@a*/T1 { }
class /*@b*/T2 { }
class /*@c*/T3 { }
class /*@d*/T4 { }
class /*@e*/T5 { }
class P
{
    const int x = 5;
    static void Main()
    {
        object o = new T1();
        Console.WriteLine(o is T1 { });
        object n = 5;
        Console.WriteLine(n is T1 { } ? "t1" : "other");
        object o2 = "str";
        Console.WriteLine(o2 is T2 y ? "t2 " + y : "no");
        Console.WriteLine(o2 switch { T3 => "t3", _ => "rest" });
        switch (o2) { case T2 z: Console.WriteLine("case t2"); break; default: Console.WriteLine("default"); break; }
        Console.WriteLine(o2 is T3);
        Console.WriteLine(o2 is T4 or T5);
        Console.WriteLine(o2 is T5 and T5);
    }
}
