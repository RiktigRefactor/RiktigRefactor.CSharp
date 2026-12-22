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
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
using System.Runtime.CompilerServices;
class P {
    int count = 3; string? name = null;
    static void Check(bool c, [CallerArgumentExpression(nameof(c))] string? e = null) => Console.WriteLine(e);
    static void Who([CallerMemberName] string? m = null) => Console.WriteLine(m);
    static int WhoI([CallerMemberName] string? m = null) { Console.WriteLine(m); return 1; }
    void Run() {
        Check(/*[a*/count > 0/*]a*/);
        /*[b*/Check(count > 0);/*]b*/
        /*[c*/Check(this.count > 0);/*]c*/
        /*[d*/Who();/*]d*/
        var x = /*[e*/WhoI() + 1/*]e*/;
        try { /*[f*/ArgumentNullException.ThrowIfNull(name);/*]f*/ } catch (Exception ex) { Console.WriteLine(ex.Message); }
        int local = -1;
        try { /*[g*/ArgumentOutOfRangeException.ThrowIfNegative(local);/*]g*/ } catch (Exception ex) { Console.WriteLine(ex.Message); }
        try { /*[h*/ArgumentOutOfRangeException.ThrowIfNegative(count - 5);/*]h*/ } catch (Exception ex) { Console.WriteLine(ex.Message); }
        try { ArgumentOutOfRangeException.ThrowIfNegative(/*[i*/local * 2/*]i*/); } catch (Exception ex) { Console.WriteLine(ex.Message); }
        System.Diagnostics.Debug.Assert(/*[j*/count > 0/*]j*/);
        /*[k*/Check(Prop > 0);/*]k*/
        /*[l*/Check(M2());/*]l*/
        /*[m*/Check(count is > 0 and < 5);/*]m*/
    }
    int Prop => 1; bool M2() => true;
    string Name { get { /*[n*/Who();/*]n*/ return ""; } }
    static void Main() { var p = new P(); p.Run(); _ = p.Name; _ = new Q(); }
}
class Q { public Q() { /*[o*/W();/*]o*/ } static void W([CallerMemberName] string? m = null) => Console.WriteLine(m);
    int f = /*[p*/W2()/*]p*/; static int W2([CallerMemberName] string? m = null) { Console.WriteLine(m); return 1; } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
