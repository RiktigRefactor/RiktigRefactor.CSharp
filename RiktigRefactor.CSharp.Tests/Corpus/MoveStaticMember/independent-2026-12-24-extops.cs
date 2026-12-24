// ATTACK a B.Target
// ATTACK b B.Target
// ATTACK c B.Target
// ATTACK d B.Target
// ATTACK e B.Target
// ATTACK f B.Target
// ATTACK g B.Target
// ATTACK h B.Target
// ATTACK i B.Target
// ATTACK j B.Target
// ATTACK k B.Target
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ops1;
namespace Ops1
{
    static class E1
    {
        extension(Vec)
        {
            public static Vec operator +(Vec a, Vec b) => new Vec(a.X + b.X);
            public static Vec operator -(Vec a) => new Vec(-a.X);
            public static bool operator <(Vec a, Vec b) => a.X < b.X;
            public static bool operator >(Vec a, Vec b) => a.X > b.X;
            public static Vec Zero => new Vec(0);
        }
        extension(Vec v)
        {
            public int Size => v.X;
            public IEnumerator<int> GetEnumerator() { yield return v.X; }
            public void Deconstruct(out int a, out int b) { a = v.X; b = 1; }
            public System.Runtime.CompilerServices.TaskAwaiter<int> GetAwaiter() => Task.FromResult(v.X).GetAwaiter();
            public void operator +=(int n) { v.Y += n; }
        }
        extension(Bag b)
        {
            public void Add(int n) { b.S += n; }
        }
    }
}
namespace B
{
    static class E2
    {
        extension(Vec)
        {
            public static Vec operator +(Vec a, Vec b) => new Vec(-1);
            public static Vec operator -(Vec a) => new Vec(-100);
            public static bool operator <(Vec a, Vec b) => true;
            public static bool operator >(Vec a, Vec b) => true;
            public static Vec Zero => new Vec(-5);
        }
        extension(Vec v)
        {
            public int Size => -7;
            public IEnumerator<int> GetEnumerator() { yield return -9; }
            public void Deconstruct(out int a, out int b) { a = -3; b = -3; }
            public System.Runtime.CompilerServices.TaskAwaiter<int> GetAwaiter() => Task.FromResult(-4).GetAwaiter();
            public void operator +=(int n) { v.Y -= 1000; }
        }
        extension(Bag b)
        {
            public void Add(int n) { b.S -= 1; }
        }
    }
    static class Target { }
}
class Vec(int x) { public int X = x; public int Y; public override string ToString() => "V" + X + "/" + Y; }
class Bag : System.Collections.IEnumerable { public int S; public System.Collections.IEnumerator GetEnumerator() => null; }
static class Source
{
    public static Vec /*@a*/Sum(Vec a, Vec b) => a + b;
    public static Vec /*@b*/Neg(Vec a) => -a;
    public static bool /*@c*/Less(Vec a, Vec b) => a < b;
    public static Vec /*@d*/Z() => Vec.Zero;
    public static int /*@e*/Sz(Vec a) => a.Size;
    public static int /*@f*/Each(Vec a) { foreach (var q in a) return q; return 0; }
    public static int /*@g*/Dec(Vec a) { var (p, q) = a; return p + q; }
    public static bool /*@h*/Pat(Vec a) => a is (5, 1);
    public static async Task<int> /*@i*/Aw(Vec a) => await a;
    public static Vec /*@j*/Comp(Vec a) { a += 3; return a; }
    public static int /*@k*/Init() => new Bag { 1, 2 }.S;
}
class P
{
    static void Main()
    {
        var v = new Vec(5);
        Console.WriteLine(Source.Sum(v, v) + " " + Source.Neg(v) + Source.Less(v, v) + Source.Z() + Source.Sz(v) + Source.Each(v) + Source.Dec(v) + Source.Pat(v) + Source.Aw(v).Result + Source.Comp(new Vec(1)) + Source.Init());
    }
}
