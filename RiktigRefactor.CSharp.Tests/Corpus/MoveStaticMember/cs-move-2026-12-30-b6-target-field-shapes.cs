// ATTACK a T1
// ATTACK b T2
// ATTACK c T3
// ATTACK d T4
// ATTACK e T5
// ATTACK f T6
using System; using System.Runtime.InteropServices;
class P { public static int /*@a*/A = 1; public static int /*@b*/B = 2; public static int /*@c*/C = 3; public static int /*@d*/D = 4; public static int /*@e*/E { get; set; } = 5; public static int /*@f*/F = 6;
  static unsafe void Main() { Console.WriteLine(A + B + C + D + E + F); Console.WriteLine(sizeof(T1) + sizeof(T2) + sizeof(T3) + " " + new T5(1) + Marshal.SizeOf<T1>()); } }
[StructLayout(LayoutKind.Explicit)] struct T1 { [FieldOffset(0)] public int X; }
struct T2 { }
ref struct T3 { int x; }
interface T4 { }
record struct T5(int G);
[Flags] enum T6 { A }
