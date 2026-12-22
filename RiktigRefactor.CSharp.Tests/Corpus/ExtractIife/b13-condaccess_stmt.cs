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
class C<T> { public T Val = default!; public T Get() { Console.WriteLine("Get"); return Val; } public void Do() => Console.WriteLine("Do"); public int I() => 1; }
class P {
    int f; P? next; int Pr { get; set; }
    static void X<T>(C<T>? c) { /*[a*/c?.Get()/*]a*/; /*[b*/c?.Do()/*]b*/; /*[c*/c?.I()/*]c*/; /*[d*/c?.Get();/*]d*/ }
    void Run() {
        /*[e*/this.f = 5/*]e*/; Console.WriteLine(f);
        /*[f*/f++/*]f*/; Console.WriteLine(f);
        var r = /*[g*/f += 3/*]g*/; Console.WriteLine(f + r);
        /*[h*/Pr = f/*]h*/; Console.WriteLine(Pr);
        var r2 = /*[i*/Pr++ + ++Pr/*]i*/; Console.WriteLine(Pr + r2);
        /*[j*/next?.f = 5/*]j*/;
        var r3 = /*[k*/next ??= new P()/*]k*/; Console.WriteLine(r3 == next);
        var r4 = /*[l*/next!.next?.f ?? next.f/*]l*/; Console.WriteLine(r4);
        /*[m*/new P()/*]m*/;
        /*[n*/next.Run2()/*]n*/;
        var r5 = /*[o*/(f, Pr) = (1, 2)/*]o*/; Console.WriteLine(r5);
    }
    void Run2() => Console.WriteLine("r2");
    static void Main() { X<int>(new C<int>()); X<string>(null); new P().Run(); }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
