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
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
enum E { A, B, C }
class P {
    static void B1(byte b) => Console.WriteLine("byte"); static void B1(long l) => Console.WriteLine("long");
    static void F(Func<byte> f) => Console.WriteLine("Fbyte"); static void F(Func<long> f) => Console.WriteLine("Flong");
    static void G(E e) => Console.WriteLine("E"); static void G(object o) => Console.WriteLine("obj");
    static void Main() {
        uint u = uint.MaxValue; E e = E.B; nuint nu = 3; ulong ul = 5; short sh = 1; byte bb = 1;
        var r1 = u + /*[a*/1/*]a*/; Console.WriteLine(r1 + " " + r1.GetType());
        var r2 = e - /*[b*/0/*]b*/; Console.WriteLine(r2 + " " + r2.GetType());
        var r3 = u & /*[c*/0xFF/*]c*/; Console.WriteLine(r3 + " " + r3.GetType());
        B1(/*[d*/1/*]d*/);
        F(() => /*[e*/1/*]e*/);
        G(/*[f*/0/*]f*/);
        var r4 = -/*[g*/2147483648/*]g*/; Console.WriteLine(r4 + " " + r4.GetType());
        Console.WriteLine(object.ReferenceEquals("ab", "a" + /*[h*/"b"/*]h*/));
        Console.WriteLine(object.ReferenceEquals("ab", $"a{/*[i*/"b"/*]i*/}"));
        Console.WriteLine(unchecked((int)/*[j*/1e20/*]j*/));
        Console.WriteLine(unchecked((uint)/*[k*/-1.5/*]k*/));
        Console.WriteLine(unchecked((byte)/*[l*/300/*]l*/));
        var r5 = nu + /*[m*/1/*]m*/; Console.WriteLine(r5 + " " + r5.GetType());
        var r6 = true ? /*[n*/1/*]n*/ : u; Console.WriteLine(r6.GetType());
        var r8 = sh + /*[p*/1/*]p*/; Console.WriteLine(r8.GetType());
        var r9 = /*[q*/1/*]q*/ + 2L; Console.WriteLine(r9.GetType());
        Console.WriteLine(e == /*[r*/0/*]r*/);
        var r10 = ul + /*[s*/1/*]s*/; Console.WriteLine(r10.GetType());
        var r11 = u * /*[t*/(2 + 3)/*]t*/; Console.WriteLine(r11.GetType());
        const int K = 3;
        var r12 = u + /*[u*/K/*]u*/; Console.WriteLine(r12.GetType());
        var r13 = u + /*[v*/(K + 1)/*]v*/; Console.WriteLine(r13.GetType());
        var r14 = /*[w*/u + K/*]w*/; Console.WriteLine(r14.GetType());
        Console.WriteLine(/*[x*/unchecked((int)1e20)/*]x*/);
        long big = /*[y*/int.MaxValue/*]y*/ + 1L; Console.WriteLine(big);
        var r15 = bb == /*[z*/1/*]z*/; Console.WriteLine(r15);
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
