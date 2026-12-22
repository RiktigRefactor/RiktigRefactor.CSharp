// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK g Extracted
using System;
class C(int n)
{
    void Show() => Console.WriteLine("n=" + n);
    int Bump() { n += 10; return 0; }
    public void A() { /*[a*/n++; Show();/*]a*/ Console.WriteLine(n); }
    public void B() { Console.WriteLine(/*[b*/Bump() + n/*]b*/); }
    public void D() { try { /*[c*/n = 100; throw new Exception();/*]c*/ } catch { } Show(); }
    public int E() => /*[d*/n * 2/*]d*/;
    public Func<int> F() { /*[e*/Func<int> f = () => n;/*]e*/ n++; return f; }
}
struct S(int n)
{
    public void Inc() => n++;
    public int G(Action a) { /*[f*/a(); return n;/*]f*/ }
    public int H() { return /*[g*/n + 1/*]g*/; }
}
class P
{
    static void Main()
    {
        var c = new C(1);
        c.A(); c.B(); c.D(); Console.WriteLine(c.E()); Console.WriteLine(c.F()());
        var s = new S(3); Console.WriteLine(s.H());
    }
}
