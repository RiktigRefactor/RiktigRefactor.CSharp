// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P<T> {
    public struct Inner { public int v; 
        public static implicit operator Inner(P<string>.Inner x) { Console.WriteLine("converted!"); return new Inner { v = -1 }; }
        public static implicit operator P<string>.Inner(Inner x) { Console.WriteLine("converted back!"); return new P<string>.Inner { v = -2 }; } }
    public static void M() { P<string>.Inner j = default; int k = 0;
        /*[sel*/k = k + 5;/*]sel*/ j.v = k;
        Console.WriteLine(j.v);
    }
}
class R { static void Main() { P<int>.M(); } }
