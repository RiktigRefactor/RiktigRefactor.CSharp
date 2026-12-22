// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
static class E {
    extension(in int i) { public ref readonly int R() => ref i; public ReadOnlySpan<int> Sp => new ReadOnlySpan<int>(in i); }
    extension(ref readonly long l) { public ref readonly long R() => ref l; }
    extension(ref int i) { public ref int W() => ref i; public Span<int> WSp => new Span<int>(ref i); }
}
class P {
    static void Main() {
        { int a = 1; ref readonly int r = ref a.R(); /*[a*/a = 5;/*]a*/ Console.WriteLine(r); }
        { int a = 1; var sp = a.Sp; /*[b*/a = 5;/*]b*/ Console.WriteLine(sp[0]); }
        { long a = 1; ref readonly long r = ref a.R(); /*[c*/a = 5;/*]c*/ Console.WriteLine(r); }
        { int a = 1; ref int r = ref a.W(); /*[d*/a = 5;/*]d*/ Console.WriteLine(r); }
        { int a = 1; var sp = a.WSp; /*[e*/a = 5;/*]e*/ Console.WriteLine(sp[0]); }
        { int a = 1; var sp = a.WSp; sp[0] = 7; var v = /*[f*/a + 1/*]f*/; Console.WriteLine(v); }
        { int a = 1; ref int r = ref a.W(); r = 9; /*[g*/Console.WriteLine(a);/*]g*/ }
        { int a = 1; ref int r = ref a.W(); int b = 0; /*[h*/b = a; a = 3;/*]h*/ r++; Console.WriteLine(a + b); }
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
