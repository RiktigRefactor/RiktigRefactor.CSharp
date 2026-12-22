// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int[] arr; public void Inc() { v++; } public readonly int Get() => v; public int P { get { v++; return v; } set { v = value; } }
  public int this[int i] { get { v++; return v; } set { v = value; } }
  public override string ToString() { v++; return "S" + v; }
  public void Deconstruct(out int a, out int b) { v++; a = v; b = v; }
  public static S operator +(S a, int b) { a.v += b; return a; }
  public void operator +=(int b) { v += b; }
  public void operator ++() { v++; }
}
interface IInc { void Inc(); int V { get; } }
struct T : IInc { public int v; public void Inc() { v++; } public int V => v; }
static class X { public static void ExtInc(this ref S s) { s.v++; } public static void RefInc(ref int x) { x++; } public static void OutSet(out int x) { x = 9; } }
[InlineArray(4)] struct Buf { int e0; }
struct Q { public int v; public override bool Equals(object? o) { v++; return true; } public override int GetHashCode() { v++; return v; } }
class P { static void Main() { Q s = default; /*[sel*/bool b = s.Equals(null); int h = s.GetHashCode();/*]sel*/ Console.WriteLine(s.v + " " + b + h); } }
