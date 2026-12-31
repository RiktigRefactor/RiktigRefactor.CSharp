// ATTACK a Q
using System;
class P { static void Main() { System.Func<object?, string> sh = o => o is System.Delegate d ? "" + d.DynamicInvoke() : o is System.Array a ? "len" + a.Length : "" + o; T.K = 1; R.X = 2; try { Console.WriteLine(sh(T.V)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } Console.WriteLine(T.K); } }
class T { public static int K = 7; internal static int Z0 = 3; public static System.Collections.Generic.List<int> /*@a*/V = new(); }
class Q { }
class R { public static int X = 1; public static int Y { get { System.Console.WriteLine("Y"); return X; } } public static int G() => X; public static double D => X; }
struct S { public int V; public S() { V = R.X; System.Console.WriteLine("S()"); } public override string ToString() => "S" + V; }
class W { public int V; public static implicit operator W(int i) { System.Console.WriteLine("conv"); return new W { V = i + R.X }; } public override string ToString() => "W" + V; }
