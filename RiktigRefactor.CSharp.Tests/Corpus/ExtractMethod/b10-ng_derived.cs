// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> { public class Inner { public object? v; public override string ToString() => typeof(T).Name + ":" + v; } }
class D<T> : P<string> { static void Use(object o) { Console.WriteLine(o); }
    public static void M() { var j = new Inner { v = "a" }; var k = new P<T>.Inner { v = "b" }; var m = new D<int>.Inner { v = "c" };
        /*[sel*/Use(j); Use(k); Use(m);/*]sel*/
    } }
class R { static void Main() { D<int>.M(); } }
