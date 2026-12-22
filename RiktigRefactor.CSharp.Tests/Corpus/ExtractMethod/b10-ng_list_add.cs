// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> {
    public class Inner { public object? v; public override string ToString() => typeof(T).Name + ":" + v;
        public static implicit operator Inner(P<string>.Inner x) { Console.WriteLine("converted!"); return new Inner { v = "conv" }; } }
    public static void M() { var j = new P<string>.Inner { v = "orig" }; var list = new List<object>();
        /*[sel*/list.Add(j);/*]sel*/
        Console.WriteLine(list[0]);
    }
}
class R { static void Main() { P<int>.M(); } }
