// ATTACK a Other
using System; using System.Runtime.InteropServices;
[StructLayout(LayoutKind.Sequential)] struct S { public int First; public int /*@a*/Second; }
class P { static void Main() { try { Console.WriteLine(Marshal.OffsetOf<S>("Second")); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
