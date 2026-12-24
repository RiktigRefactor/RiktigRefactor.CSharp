// ATTACK inlarr X
// ATTACK inlarr2 X
// ATTACK tparamcap X
using System;
using System.Runtime.CompilerServices;
[InlineArray(2)] struct Buf { int e; }
interface IBump { int Bump(); int Value { get; } }
struct Counter : IBump { public int N; public int Bump() { N++; return N * 10; } public int Value => N; }
static class Program
{
    static void A()
    {
        var buf = new Buf();
        Span<int> sp = buf;
        /*[inlarr*/sp[0] = 42; Console.WriteLine(buf[0]);/*]inlarr*/
    }
    static void B()
    {
        var buf = new Buf();
        Span<int> sp = buf;
        /*[inlarr2*/buf[1] = 7;/*]inlarr2*/
        Console.WriteLine(sp[1]);
    }
    static void C<T>(T x) where T : IBump
    {
        Func<int> read = () => x.Value;
        /*[tparamcap*/Console.WriteLine(x.Value + read());/*]tparamcap*/
        x.Bump();
        Console.WriteLine(read());
    }
    static void Main() { A(); B(); C(new Counter()); }
}
