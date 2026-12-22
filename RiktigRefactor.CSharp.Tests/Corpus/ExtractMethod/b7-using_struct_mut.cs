// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int[] arr; public event Action? E; public void Inc() { v++; } public readonly int Get() => v; public int P { get { v++; return v; } set { v = value; } }
  public int this[int i] { get { v++; return v; } set { v = value; } }
  public override string ToString() { v++; return "S" + v; }
  public void Deconstruct(out int a, out int b) { v++; a = v; b = v; }
  public void operator +=(int b) { v += b; }
  public void Fire() => E?.Invoke();
}
static class X { public static void ExtInc(this ref S s) { s.v++; } public static void RefInc(ref int x) { x++; } public static void OutSet(out int x) { x = 9; } public static void InRead(in S s) { } }
struct DS : IDisposable { public int v; public void Inc() { v++; } public void Dispose() { Console.WriteLine("d" + v); } }
class P { static void Main() { using (var s = new DS()) { /*[sel*/s.Inc();/*]sel*/ Console.WriteLine(s.v); } } }
