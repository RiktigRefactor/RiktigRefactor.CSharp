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
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
class C {
    public int P1 { get => /*[a*/field + 1/*]a*/; set => field = /*[b*/value * 2/*]b*/; }
    public static int P2 { get => /*[c*/field + 1/*]c*/; set { /*[d*/field = value;/*]d*/ } }
    public int P3 { get { /*[e*/field++;/*]e*/ return field; } }
    public int P4 { get; set { /*[f*/field = value + P1;/*]f*/ } }
    public string? Name { get; set; } public C? Next;
    public event Action? Ev;
    public void Fire() { /*[g*/Ev?.Invoke();/*]g*/ }
    public void Sub() { /*[h*/Ev += H;/*]h*/ /*[i*/Ev -= H;/*]i*/ Console.WriteLine(Ev == null); }
    void H() { }
    public void NCA(C? c) { /*[j*/c?.Name = Mk();/*]j*/ c?.Name = /*[k*/Mk()/*]k*/; /*[l*/c?.Next?.Name = Mk()/*]l*/; /*[m*/c?.P1 += 2;/*]m*/ }
    static string Mk() { Console.WriteLine("Mk"); return "n"; }
}
static class Exts {
    extension(string s) {
        public int Len2 => /*[n*/s.Length * 2/*]n*/;
        public int Twice() { return /*[o*/s.Len2 + 1/*]o*/; }
        public static string Mk2() => /*[p*/string.Empty + "z"/*]p*/;
    }
    extension(ref int i) { public void Bump() { /*[q*/i++;/*]q*/ } }
    extension<T>(IEnumerable<T> xs) { public int Cnt => /*[r*/xs.Count()/*]r*/; }
}
class P { static void Main() {
    var c = new C(); c.P1 = 3; Console.WriteLine(c.P1); C.P2 = 4; Console.WriteLine(C.P2); Console.WriteLine(c.P3); c.P4 = 1; Console.WriteLine(c.P4);
    c.Fire(); c.Sub(); c.NCA(null); c.NCA(c); Console.WriteLine(c.Name + c.P1);
    Console.WriteLine("abc".Len2 + "abc".Twice() + string.Mk2()); int i = 1; i.Bump(); Console.WriteLine(i);
    Console.WriteLine(/*[s*/"abc".Len2/*]s*/); /*[t*/i.Bump();/*]t*/ Console.WriteLine(i); Console.WriteLine(/*[u*/new[] { 1 }.Cnt/*]u*/);
} }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
