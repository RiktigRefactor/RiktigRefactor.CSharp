// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
ref struct D
{
    public void Dispose([CallerFilePath] string f = "") => Console.WriteLine("dispose " + Path.GetFileName(f));
}
class E
{
    public E GetEnumerator() { return this; }
    public int this[int i, [CallerFilePath] string f = ""] { get { Console.WriteLine("idx " + Path.GetFileName(f)); return 0; } }
    public bool MoveNext() => false;
    public int Current => 0;
}
class L : IEnumerable
{
    public void Add(int x, [CallerFilePath] string f = "") => Console.WriteLine("add " + Path.GetFileName(f));
    public IEnumerator GetEnumerator() => throw new Exception();
}
[InterpolatedStringHandler]
struct H
{
    public H(int l, int f, [CallerFilePath] string p = "") { Console.WriteLine("h " + Path.GetFileName(p)); }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T v) { }
}
class C { public C([CallerFilePath] string f = "") => Console.WriteLine("ctor " + Path.GetFileName(f)); 
  public static implicit operator C(int x) => new C(); }
class P
{
    public static void /*@a*/A() { using var d = new D(); }
    public static void /*@b*/B() { _ = new E()[0]; }
    public static void /*@c*/Cc() { var l = new L { 1 }; }
    public static void /*@d*/Dd() { Take($"x{1}"); }
    public static void /*@e*/Ee() { C c = new(); }
    internal static void Take(H h) { }
    static void Main() { A(); B(); Cc(); Dd(); Ee(); }
}
//// FILE Q.cs
class Q { }
