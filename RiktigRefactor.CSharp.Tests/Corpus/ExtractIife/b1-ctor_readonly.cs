// ATTACK s -
// ATTACK sel -
// ATTACK g -
// ATTACK p -
// ATTACK e -
// ATTACK i -
struct S { public int x; public void Inc() => x++; }
class C {
    readonly S f;
    readonly int g;
    public int Prop { get; }
    static readonly S sf;
    static C() { /*[s*/sf.Inc();/*]s*/ Console.WriteLine(sf.x); }
    public C() {
        /*[sel*/f.Inc();/*]sel*/
        /*[g*/g = 5;/*]g*/
        /*[p*/Prop = 6;/*]p*/
        Console.WriteLine(f.x + " " + g + " " + Prop);
        Console.WriteLine(/*[e*/Bump(ref g)/*]e*/);
        Console.WriteLine(g);
    }
    static int Bump(ref int v) => v += 100;
    public int Init { init { /*[i*/f.Inc(); Console.WriteLine(f.x + value);/*]i*/ } }
}
class P { static void Main() { var c = new C { Init = 3 }; } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
