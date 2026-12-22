// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> {
    public class Inner { public object? v; public override string ToString() => typeof(T).Name + ":" + v;
        public static implicit operator Inner(P<string>.Inner x) { Console.WriteLine("converted!"); return new Inner { v = "conv" }; } }
    static void Use(object o) { Console.WriteLine(o); }
    public static void M() { 
        /*[sel*/var j = new P<string>.Inner { v = "orig" };/*]sel*/
        Use(j);
    }
}
class R { static void Main() { P<int>.M(); } }
