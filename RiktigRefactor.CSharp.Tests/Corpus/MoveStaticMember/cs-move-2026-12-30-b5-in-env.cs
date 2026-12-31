// ATTACK a Q
// ATTACK b Q
using System;
class P { static void Main() { System.Func<object?, string> sh = o => o is System.Delegate d ? "" + d.DynamicInvoke() : o is System.Array a ? "len" + a.Length : "" + o; T.K = 1; T.A = 1; R.X = 2; try { Console.WriteLine(sh(Q.V)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } Console.WriteLine(T.K + T.A); } }
class T { public static int /*@a*/K; public static int /*@b*/A { get; set; } }
class Q { static int Z0 = 3; public static int V = System.Environment.TickCount * 0 + R.X; }
class R { public static int X = 1; public static int Y { get { System.Console.WriteLine("Y"); return X; } } public static int G() => X; public static double D => X; }
struct S { public int V; public S() { V = R.X; System.Console.WriteLine("S()"); } public override string ToString() => "S" + V; }
class W { public int V; public static implicit operator W(int i) { System.Console.WriteLine("conv"); return new W { V = i + R.X }; } public override string ToString() => "W" + V; }
