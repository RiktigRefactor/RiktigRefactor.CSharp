// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> {
    public class Inner { public object? v; public override string ToString() => typeof(T).Name + ":" + v; }
    static void Use(object o) { Console.WriteLine(o.GetType()); }
    public static void M() { var j = new List<P<string>.Inner>();
        /*[sel*/Use(j);/*]sel*/
    }
}
class R { static void Main() { P<int>.M(); } }
