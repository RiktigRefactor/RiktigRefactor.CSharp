// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> {
    public class Inner { public object? v; public override string ToString() => typeof(T).Name + ":" + v;
        public static implicit operator Inner(P<string>.Inner x) { Console.WriteLine("converted!"); return new Inner { v = "conv" }; } }
    static P<string>.Inner Make(int n) => new P<string>.Inner { v = "orig" + n };
    public static void M() { int n = 1;
        object o = /*[sel*/Make(n + 1)/*]sel*/;
        Console.WriteLine(o);
    }
}
class R { static void Main() { P<int>.M(); } }
