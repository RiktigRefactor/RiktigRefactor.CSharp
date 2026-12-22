// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class Base { public string Name = "b"; }
class P<T> {
    public class Inner : Base { 
        public static implicit operator Inner(P<string>.Inner x) { Console.WriteLine("converted!"); return new Inner { Name = "conv" }; } }
    public static void M() { var j = new P<string>.Inner { Name = "orig" };
        /*[sel*/Console.WriteLine(j.Name);/*]sel*/
    }
}
class R { static void Main() { P<int>.M(); } }
