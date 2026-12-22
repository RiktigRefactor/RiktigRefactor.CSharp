// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
class C {
    public static int P { get { int @field = 5; return /*[a*/@field + 1/*]a*/; } }
    public int Q { get { int @field = 5; var r = /*[b*/@field * 2/*]b*/; return r; } }
    public static int R { get { int @field = 5; /*[c*/@field++;/*]c*/ return @field; } }
    public int S { get { int @field = 5; /*[d*/@field++;/*]d*/ return @field; } set { int @field = value; /*[e*/Console.WriteLine(@field + value);/*]e*/ } }
    public static int T { get { int @field = 5; /*[f*/Console.WriteLine(@field);/*]f*/ return field; } set => field = value; }
    public int U { get { int @value = 3; return /*[g*/@value + 1/*]g*/; } set { var v = /*[h*/@value + 1/*]h*/; Console.WriteLine(v); } }
    public event Action E { add { int @field = 1; /*[i*/Console.WriteLine(@field + (value == null ? 0 : 1));/*]i*/ } remove { } }
    public int this[int field] { get { return /*[j*/field + 1/*]j*/; } }
    public static int V { get { Func<int, int> f = @field => @field + 1; int x = 4; return /*[k*/f(x)/*]k*/; } }
    public static int W { get { int x = 4; int @field = 2; return /*[l*/x + new[] { 1 }.Select(@field => @field + 1).Sum() + @field/*]l*/; } }
}
class P { static void Main() { var c = new C(); C.T = 99;
    Console.WriteLine(C.P + " " + c.Q + " " + C.R + " " + c.S + " " + C.T + " " + c.U + " " + c[3] + " " + C.V + " " + C.W); c.S = 2; c.U = 7; c.E += () => { }; } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
