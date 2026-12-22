// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> {
    public class Inner { public object? v; public override string ToString() => typeof(T).Name + ":" + v; }
    static void Use(object o) { Console.WriteLine(o); }
    public static void M<U>() { var j = new P<U>.Inner { v = "orig" };
        /*[sel*/Use(j);/*]sel*/
    }
}
class R { static void Main() { P<int>.M<int>(); } }
